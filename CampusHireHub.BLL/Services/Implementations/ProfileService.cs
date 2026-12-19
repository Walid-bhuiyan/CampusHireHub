using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Repositories.Interfaces;

namespace CampusHireHub.BLL.Services.Implementations;

public class ProfileService : IProfileService
{
    private readonly IProfileRepository _profiles;
    private readonly IProfileQueryRepository _queries;
    private readonly ISkillRepository _skills;
    private readonly IReviewRepository _reviews;
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly IFileStorageService _fileStorage;
    private readonly IMapper _mapper;

    public ProfileService(IProfileRepository profiles, IProfileQueryRepository queries,
        ISkillRepository skills, IReviewRepository reviews, IUserRepository users,
        IRefreshTokenRepository refreshTokens, ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments, IFileStorageService fileStorage, IMapper mapper)
    {
        _users = users;
        _refreshTokens = refreshTokens;
        _tasks = tasks;
        _assignments = assignments;
        _fileStorage = fileStorage;
        _profiles = profiles;
        _queries = queries;
        _skills = skills;
        _reviews = reviews;
        _mapper = mapper;
    }

    public async Task<ProfileResponseDto> GetAsync(int userId)
    {
        var profile = await _profiles.GetByUserIdAsync(userId)
            ?? throw AppException.NotFound("Profile not found");
        return _mapper.Map<ProfileResponseDto>(profile);
    }

    public async Task<ProfileResponseDto> UpdateAsync(int userId, UpdateProfileDto dto)
    {
        // profile is not created at register, the first PUT creates it
        var profile = await _profiles.GetByUserIdAsync(userId);
        if (profile == null)
        {
            profile = new CampusHireHub.DAL.Model.Profile { UserId = userId, CreatedAt = DateTime.UtcNow };
            await _profiles.AddAsync(profile);
        }
        profile.University = dto.University.Trim();
        profile.Department = dto.Department.Trim();
        profile.StudentId = dto.StudentId?.Trim();
        profile.Bio = dto.Bio?.Trim();
        profile.PhoneNumber = dto.PhoneNumber?.Trim();
        profile.UpdatedAt = DateTime.UtcNow;
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(profile, new ValidationContext(profile), results, true))
            throw AppException.BadRequest(string.Join(" ", results.Select(r => r.ErrorMessage)));
        await _profiles.SaveChangesAsync();
        return _mapper.Map<ProfileResponseDto>(profile);
    }

    public async Task<PublicProfileDto> GetPublicAsync(int userId)
    {
        var profile = await _queries.GetPublicProfileAsync(userId)
            ?? throw AppException.NotFound("Profile not found");
        var skills = await _skills.GetUserSkillsAsync(userId);
        var reviews = await _reviews.GetPublicByUserAsync(userId);
        return new PublicProfileDto
        {
            UserId = userId,
            FullName = profile.User.FullName,
            University = profile.University,
            Bio = profile.Bio,
            ProfilePictureUrl = profile.ProfilePictureUrl == null ? null : $"/api/users/{userId}/picture",
            Skills = _mapper.Map<List<SkillResponseDto>>(skills.Select(s => s.Skill).ToList()),
            AverageRating = reviews.Count == 0 ? 0 : reviews.Average(r => (double)r.Rating),
            ReviewCount = reviews.Count,
            CompletedTaskCount = await _queries.CountCompletedTasksAsync(userId)
        };
    }

    public async Task<List<ReviewDto>> GetPublicReviewsAsync(int userId)
    {
        var reviews = await _reviews.GetPublicByUserAsync(userId);
        return _mapper.Map<List<ReviewDto>>(reviews);
    }

    public async Task<ProfileResponseDto> UploadPictureAsync(int userId, UploadFileDto file)
    {
        var profile = await _profiles.GetByUserIdAsync(userId)
            ?? throw AppException.NotFound("Create your profile first");

        string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
            throw AppException.BadRequest("Only jpg, jpeg, png or webp images are allowed");
        if (file.Size <= 0 || file.Size > 2 * 1024 * 1024)
            throw AppException.BadRequest("Picture size must be between 1 byte and 2 MB");

        string newPath = _fileStorage.Save($"profiles/{userId}", Guid.NewGuid() + ext, file.Content);
        if (profile.ProfilePictureUrl != null)
            _fileStorage.Delete(profile.ProfilePictureUrl);

        profile.ProfilePictureUrl = newPath;
        profile.UpdatedAt = DateTime.UtcNow;
        await _profiles.SaveChangesAsync();
        return _mapper.Map<ProfileResponseDto>(profile);
    }

    public async Task DeletePictureAsync(int userId)
    {
        var profile = await _profiles.GetByUserIdAsync(userId)
            ?? throw AppException.NotFound("Profile not found");
        if (profile.ProfilePictureUrl == null)
            return;

        _fileStorage.Delete(profile.ProfilePictureUrl);
        profile.ProfilePictureUrl = null;
        profile.UpdatedAt = DateTime.UtcNow;
        await _profiles.SaveChangesAsync();
    }

    public async Task<CampusHireHub.BLL.DTOs.Task.AttachmentStreamDto> GetPictureAsync(int userId)
    {
        var profile = await _profiles.GetByUserIdAsync(userId);
        if (profile?.ProfilePictureUrl == null)
            throw AppException.NotFound("Picture not found");

        string ext = Path.GetExtension(profile.ProfilePictureUrl).ToLowerInvariant();
        return new CampusHireHub.BLL.DTOs.Task.AttachmentStreamDto
        {
            Stream = _fileStorage.OpenRead(profile.ProfilePictureUrl),
            ContentType = ext == ".png" ? "image/png" : ext == ".webp" ? "image/webp" : "image/jpeg",
            FileName = "profile" + ext
        };
    }

    // soft delete. not allowed while the user still has running work
    public async Task DeactivateAccountAsync(int userId, string password)
    {
        var user = await _users.GetByIdAsync(userId);
        if (user == null || user.IsDeleted)
            throw AppException.NotFound("User not found");
        if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
            throw AppException.BadRequest("Password is incorrect");

        var posted = await _tasks.GetByPosterAsync(userId);
        if (posted.Any(t => t.Status == "Open" || t.Status == "InProgress" || t.Status == "Submitted"))
            throw AppException.Conflict("You have open or running tasks. Finish, cancel or delete them first");
        var work = await _assignments.GetByWorkerAsync(userId);
        if (work.Any(a => a.Status == "Active"))
            throw AppException.Conflict("You are still working on a task. Finish or abandon it first");

        user.IsDeleted = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _users.UpdateAsync(user);
        await _refreshTokens.RevokeAllForUserAsync(userId);
    }
}
