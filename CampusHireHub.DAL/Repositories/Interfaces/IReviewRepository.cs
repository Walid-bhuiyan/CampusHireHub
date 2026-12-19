using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(int id);
    Task<Review?> GetByAssignmentAndDirectionAsync(int assignmentId, string direction);
    Task<List<Review>> GetPublicByTaskAsync(int taskId);
    Task<List<Review>> GetPublicByUserAsync(int userId);
    Task AddAsync(Review review);
    Task SaveChangesAsync();
}