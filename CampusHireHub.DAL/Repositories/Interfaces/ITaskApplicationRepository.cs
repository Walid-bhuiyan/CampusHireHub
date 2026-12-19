using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskApplicationRepository
    {
        Task<TaskApplication?> GetByIdAsync(int id);
        Task<List<TaskApplication>> GetByTaskAsync(int taskId);
        Task<List<TaskApplication>> GetByApplicantAsync(int applicantId);
        Task<bool> HasOpenApplicationAsync(int taskId, int applicantId);
        Task<bool> TaskHasAcceptedApplicationAsync(int taskId);
        Task AddAsync(TaskApplication application);
        Task UpdateAsync(TaskApplication application);
        Task<TaskAssignment> AcceptAsync(TaskApplication application);
    }
}
