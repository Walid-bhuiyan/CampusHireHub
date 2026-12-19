using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces;

public interface ISubmissionRepository
{
    Task<Submission?> GetByIdAsync(int id);
    Task<List<Submission>> GetByTaskAsync(int taskId);
    Task<List<Submission>> GetPendingBeforeAsync(DateTime cutoff);
    Task AddAsync(Submission submission);
    Task SaveChangesAsync();
}