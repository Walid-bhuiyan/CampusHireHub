using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations;

public class SubmissionRepository : ISubmissionRepository
{
    private readonly AppDbContext _db;

    public SubmissionRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Submission?> GetByIdAsync(int id)
    {
        return await _db.Submissions
            .Include(s => s.Assignment).ThenInclude(a => a.Task)
            .Include(s => s.Files)
            .Include(s => s.Links)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<List<Submission>> GetByTaskAsync(int taskId)
    {
        return await _db.Submissions
            .AsNoTracking()
            .Include(s => s.Files)
            .Include(s => s.Links)
            .Where(s => s.Assignment.TaskId == taskId)
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<List<Submission>> GetPendingBeforeAsync(DateTime cutoff)
    {
        return await _db.Submissions
            .Include(s => s.Assignment).ThenInclude(a => a.Task)
            .Where(s => s.Status == "Pending" && s.CreatedAt <= cutoff)
            .ToListAsync();
    }

    public async Task AddAsync(Submission submission)
    {
        await _db.Submissions.AddAsync(submission);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}