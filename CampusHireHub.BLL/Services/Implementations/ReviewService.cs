using System.ComponentModel.DataAnnotations;
using AutoMapper;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;

namespace CampusHireHub.BLL.Services.Implementations;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _reviews;
    private readonly ITaskItemRepository _tasks;
    private readonly ITaskAssignmentRepository _assignments;
    private readonly IMapper _mapper;

    public ReviewService(IReviewRepository reviews, ITaskItemRepository tasks,
        ITaskAssignmentRepository assignments, IMapper mapper)
    {
        _reviews = reviews;
        _tasks = tasks;
        _assignments = assignments;
        _mapper = mapper;
    }

    public async Task<List<ReviewDto>> GetPublicByTaskAsync(int taskId)
    {
        if (await _tasks.GetByIdAsync(taskId) == null)
            throw AppException.NotFound("Task not found");
        return _mapper.Map<List<ReviewDto>>(await _reviews.GetPublicByTaskAsync(taskId));
    }

    public async Task<ReviewDto> CreateAsync(int assignmentId, string direction, ReviewInputDto dto)
    {
        Validate(dto);
        if (direction != "PosterToWorker" && direction != "WorkerToPoster")
            throw AppException.BadRequest("Invalid review direction");
        var assignment = await _assignments.GetByIdAsync(assignmentId)
            ?? throw AppException.NotFound("Assignment not found");
        var now = DateTime.UtcNow;
        if (assignment.Status != "Completed" || assignment.Task.Status != "Completed" ||
            assignment.Task.IsDeleted || assignment.EndedAt == null ||
            assignment.EndedAt > now || assignment.EndedAt < now.AddDays(-30))
            throw AppException.Conflict("Review is available within 30 days of completion");
        if (await _reviews.GetByAssignmentAndDirectionAsync(assignmentId, direction) != null)
            throw AppException.Conflict("A review already exists for this direction");
        var review = new Review
        {
            AssignmentId = assignmentId,
            Direction = direction,
            Rating = dto.Rating,
            Comment = dto.Comment?.Trim(),
            CreatedAt = now,
            UpdatedAt = now
        };
        await _reviews.AddAsync(review);
        await _reviews.SaveChangesAsync();
        return _mapper.Map<ReviewDto>(review);
    }

    public async Task<ReviewDto> UpdateAsync(int id, ReviewInputDto dto)
    {
        Validate(dto);
        var review = await _reviews.GetByIdAsync(id)
            ?? throw AppException.NotFound("Review not found");
        var now = DateTime.UtcNow;
        if (review.IsHidden || now > review.CreatedAt.AddHours(24))
            throw AppException.Conflict("Review cannot be edited");
        review.Rating = dto.Rating;
        review.Comment = dto.Comment?.Trim();
        review.EditedAt = now;
        review.UpdatedAt = now;
        await _reviews.SaveChangesAsync();
        return _mapper.Map<ReviewDto>(review);
    }

    private static void Validate(ReviewInputDto dto)
    {
        var results = new List<ValidationResult>();
        if (!Validator.TryValidateObject(dto, new ValidationContext(dto), results, true))
            throw AppException.BadRequest(string.Join(" ", results.Select(r => r.ErrorMessage)));
    }
}