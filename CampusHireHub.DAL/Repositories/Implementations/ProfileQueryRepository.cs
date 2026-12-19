using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations;

public class ProfileQueryRepository : IProfileQueryRepository
{
    private readonly AppDbContext _db;

    public ProfileQueryRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Profile?> GetPublicProfileAsync(int userId)
    {
        return await _db.Profiles.AsNoTracking().Include(p => p.User)
            .FirstOrDefaultAsync(p => p.UserId == userId && !p.User.IsDeleted);
    }

    public async Task<int> CountCompletedTasksAsync(int userId)
    {
        return await _db.TaskAssignments.CountAsync(a =>
            a.WorkerId == userId && a.Status == "Completed" && !a.Task.IsDeleted);
    }
}