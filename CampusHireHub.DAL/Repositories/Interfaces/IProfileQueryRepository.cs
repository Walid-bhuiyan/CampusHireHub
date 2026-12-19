using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces;

public interface IProfileQueryRepository
{
    Task<Profile?> GetPublicProfileAsync(int userId);
    Task<int> CountCompletedTasksAsync(int userId);
}