using CampusHireHub.BLL.DTOs.Application;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface ITaskAssignmentService
    {
        Task<List<AssignmentDto>> GetMyAssignmentsAsync(int userId);
        Task<List<AssignmentDto>> GetPostedAssignmentsAsync(int userId);
        Task<List<AssignmentDto>> GetTaskAssignmentsAsync(int userId, int taskId);
        Task<AssignmentDto> GetByIdAsync(int userId, int assignmentId);
        Task<AssignmentDto> AbandonAsync(int userId, int assignmentId, string? reason);
        Task<AssignmentDto> CancelAsync(int userId, int assignmentId, string reason);
    }
}
