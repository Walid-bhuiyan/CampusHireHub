using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations;

public class ProfileRepository : IProfileRepository
{
    private readonly AppDbContext _context;

    public ProfileRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Profile?> GetByUserIdAsync(int userId)
    {
        return await _context.Profiles
            .FirstOrDefaultAsync(p => p.UserId == userId);
    }

    public async Task AddAsync(Profile profile)
    {
        await _context.Profiles.AddAsync(profile);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}