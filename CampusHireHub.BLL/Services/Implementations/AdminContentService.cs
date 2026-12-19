using CampusHireHub.BLL.DTOs.Task;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class AdminContentService : IAdminContentService
    {
        private readonly ITaskItemRepository _taskRepo;
        private readonly IReviewRepository _reviewRepo;
        private readonly ISkillRepository _skillRepo;
        private readonly IAdminActionLogService _logService;

        public AdminContentService(ITaskItemRepository taskRepo, IReviewRepository reviewRepo,
            ISkillRepository skillRepo, IAdminActionLogService logService)
        {
            _taskRepo = taskRepo;
            _reviewRepo = reviewRepo;
            _skillRepo = skillRepo;
            _logService = logService;
        }

        public async Task<List<TaskDto>> GetTasksAsync(string? status)
        {
            var tasks = await _taskRepo.GetAllForAdminAsync(status);
            return tasks.Select(t => new TaskDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CategoryId = t.CategoryId,
                CategoryName = t.Category?.Name ?? string.Empty,
                PosterId = t.PosterId,
                PosterName = t.Poster?.FullName ?? string.Empty,
                Budget = t.Budget,
                Deadline = t.Deadline,
                Status = t.Status,
                CompletedAt = t.CompletedAt,
                CancelReason = t.CancelReason,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt
            }).ToList();
        }

        public async Task CancelTaskAsync(int adminId, int taskId, string reason)
        {
            var task = await _taskRepo.GetDetailAsync(taskId) ?? throw AppException.NotFound("Task not found");
            if (task.Status == "Completed" || task.Status == "Cancelled")
                throw AppException.BadRequest("This task is already " + task.Status.ToLower());

            await CancelAsync(task, "Cancelled by admin: " + reason.Trim());
            await _logService.CreateLogAsync(adminId, "CancelTask", "Task", taskId, reason.Trim());
        }

        public async Task DeleteTaskAsync(int adminId, int taskId, string reason)
        {
            var task = await _taskRepo.GetDetailAsync(taskId) ?? throw AppException.NotFound("Task not found");
            if (task.Status == "Completed")
                throw AppException.BadRequest("Completed tasks can not be deleted");

            // running work is cancelled first so nobody is left with an active assignment
            if (task.Status != "Cancelled" && task.Status != "Expired")
                await CancelAsync(task, "Removed by admin: " + reason.Trim());

            task.IsDeleted = true;
            task.UpdatedAt = DateTime.UtcNow;
            await _taskRepo.SaveChangesAsync();
            await _logService.CreateLogAsync(adminId, "DeleteTask", "Task", taskId, reason.Trim());
        }

        public async Task SetReviewHiddenAsync(int adminId, int reviewId, bool hidden)
        {
            var review = await _reviewRepo.GetByIdAsync(reviewId) ?? throw AppException.NotFound("Review not found");
            if (review.IsHidden == hidden)
                throw AppException.BadRequest(hidden ? "Review is already hidden" : "Review is not hidden");

            review.IsHidden = hidden;
            review.UpdatedAt = DateTime.UtcNow;
            await _reviewRepo.SaveChangesAsync();
            await _logService.CreateLogAsync(adminId, hidden ? "HideReview" : "UnhideReview", "Review", reviewId, null);
        }

        public async Task DeleteSkillAsync(int adminId, int skillId)
        {
            var skill = await _skillRepo.GetByIdAsync(skillId) ?? throw AppException.NotFound("Skill not found");
            if (await _skillRepo.IsUsedAsync(skillId))
                throw AppException.Conflict("This skill is used by users or tasks, so it can not be deleted");

            _skillRepo.RemoveSkill(skill);
            await _skillRepo.SaveChangesAsync();
            await _logService.CreateLogAsync(adminId, "DeleteSkill", "Skill", skillId, skill.Name);
        }

        private async Task CancelAsync(CampusHireHub.DAL.Model.TaskItem task, string reason)
        {
            if (reason.Length > 500)
                reason = reason.Substring(0, 500);
            try
            {
                await _taskRepo.CancelAsync(task, reason);
            }
            catch (DbUpdateConcurrencyException)
            {
                throw AppException.Conflict("This task was changed by someone else. Please refresh and try again");
            }
        }
    }
}
