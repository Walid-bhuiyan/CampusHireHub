using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces;

public interface IProfileRepository
{
    Task<Profile?> GetByUserIdAsync(int userId);

    Task AddAsync(Profile profile);

    Task SaveChangesAsync();
}