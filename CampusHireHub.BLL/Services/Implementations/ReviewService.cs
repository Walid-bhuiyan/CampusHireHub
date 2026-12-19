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

    public async Task<ReviewDto> CreateAsync(int userId, int taskId, ReviewInputDto dto)
    {
        Validate(dto);
        var task = await _tasks.GetByIdAsync(taskId) ?? throw AppException.NotFound("Task not found");
        var completed = (await _assignments.GetByTaskAsync(taskId)).FirstOrDefault(a => a.Status == "Completed")
            ?? throw AppException.Conflict("Only completed tasks can be reviewed");

        // poster reviews the worker, worker reviews the poster, nobody else
        string direction;
        if (task.PosterId == userId)
            direction = "PosterToWorker";
        else if (completed.WorkerId == userId)
            direction = "WorkerToPoster";
        else
            throw AppException.Forbidden("Only the poster or the worker of this task can review");

        var assignment = await _assignments.GetByIdAsync(completed.Id)
            ?? throw AppException.NotFound("Assignment not found");
        int assignmentId = assignment.Id;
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

    public async Task<ReviewDto> UpdateAsync(int userId, int id, ReviewInputDto dto)
    {
        Validate(dto);
        var review = await _reviews.GetByIdAsync(id)
            ?? throw AppException.NotFound("Review not found");
        int reviewerId = review.Direction == "PosterToWorker" ? review.Assignment.Task.PosterId : review.Assignment.WorkerId;
        if (reviewerId != userId)
            throw AppException.Forbidden("You can only edit your own review");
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