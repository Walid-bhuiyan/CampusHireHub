using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations;

public class SkillRepository : ISkillRepository
{
    private readonly AppDbContext _context;

    public SkillRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Skill?> GetByNormalizedNameAsync(string name)
    {
        string normalizedName = name.Trim().ToLower();

        return await _context.Skills
            .FirstOrDefaultAsync(s =>
                s.Name.Trim().ToLower() == normalizedName);
    }

    public async Task<List<Skill>> SearchAsync(string search)
    {
        string term = search.Trim().ToLower();

        return await _context.Skills
            .AsNoTracking()
            .Where(s => s.Name.ToLower().Contains(term))
            .OrderBy(s => s.Name)
            .Take(10)
            .ToListAsync();
    }

    public async Task<List<UserSkill>> GetUserSkillsAsync(int userId)
    {
        return await _context.UserSkills
            .Include(us => us.Skill)
            .Where(us => us.UserId == userId)
            .ToListAsync();
    }

    public async Task AddSkillAsync(Skill skill)
    {
        await _context.Skills.AddAsync(skill);
    }

    public async Task AddUserSkillAsync(UserSkill userSkill)
    {
        await _context.UserSkills.AddAsync(userSkill);
    }

    public void RemoveUserSkills(List<UserSkill> userSkills)
    {
        _context.UserSkills.RemoveRange(userSkills);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}