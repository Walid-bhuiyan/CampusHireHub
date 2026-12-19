using CampusHireHub.BLL.DTOs.Task;

namespace CampusHireHub.BLL.Services.Interfaces
{
    // admin actions on tasks, reviews and skills
    public interface IAdminContentService
    {
        Task<List<TaskDto>> GetTasksAsync(string? status);
        Task CancelTaskAsync(int adminId, int taskId, string reason);
        Task DeleteTaskAsync(int adminId, int taskId, string reason);
        Task SetReviewHiddenAsync(int adminId, int reviewId, bool hidden);
        Task DeleteSkillAsync(int adminId, int skillId);
    }
}
