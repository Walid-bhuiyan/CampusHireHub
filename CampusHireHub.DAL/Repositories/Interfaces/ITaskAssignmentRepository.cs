using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskAssignmentRepository
    {
        Task<TaskAssignment?> GetByIdAsync(int id);
        Task<List<TaskAssignment>> GetByWorkerAsync(int workerId);
        Task<List<TaskAssignment>> GetByTaskAsync(int taskId);
        Task<List<TaskAssignment>> GetByPosterAsync(int posterId);
        Task EndAsync(TaskAssignment assignment, string status, string? note);
    }
}
