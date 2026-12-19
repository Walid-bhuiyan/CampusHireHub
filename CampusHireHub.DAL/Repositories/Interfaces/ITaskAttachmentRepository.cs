using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskAttachmentRepository
    {
        Task<TaskAttachment?> GetByIdAsync(int id);
        Task<TaskAttachment?> GetByIdAndTaskAsync(int id, int taskId);
        Task<List<TaskAttachment>> GetByTaskAsync(int taskId);
        Task<int> CountByTaskAsync(int taskId);
        Task AddAsync(TaskAttachment attachment);
        Task DeleteAsync(TaskAttachment attachment);
    }
}
