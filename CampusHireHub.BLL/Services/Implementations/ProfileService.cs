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
    private readonly IMapper _mapper;

    public ProfileService(IProfileRepository profiles, IProfileQueryRepository queries,
        ISkillRepository skills, IReviewRepository reviews, IMapper mapper)
    {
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
        var profile = await _profiles.GetByUserIdAsync(userId)
            ?? throw AppException.NotFound("Profile not found");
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
            ProfilePictureUrl = profile.ProfilePictureUrl,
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
}