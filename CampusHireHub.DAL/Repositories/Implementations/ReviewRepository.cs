using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations;

public class ReviewRepository : IReviewRepository
{
    private readonly AppDbContext _db;

    public ReviewRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Review?> GetByIdAsync(int id)
    {
        return await _db.Reviews.Include(r => r.Assignment)
            .ThenInclude(a => a.Task).FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Review?> GetByAssignmentAndDirectionAsync(int assignmentId, string direction)
    {
        return await _db.Reviews.FirstOrDefaultAsync(r =>
            r.AssignmentId == assignmentId && r.Direction == direction);
    }

    public async Task<List<Review>> GetPublicByTaskAsync(int taskId)
    {
        return await _db.Reviews.AsNoTracking()
            .Where(r => !r.IsHidden && r.Assignment.TaskId == taskId && !r.Assignment.Task.IsDeleted)
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task<List<Review>> GetPublicByUserAsync(int userId)
    {
        return await _db.Reviews.AsNoTracking()
            .Where(r => !r.IsHidden && !r.Assignment.Task.IsDeleted &&
                ((r.Direction == "PosterToWorker" && r.Assignment.WorkerId == userId) ||
                 (r.Direction == "WorkerToPoster" && r.Assignment.Task.PosterId == userId)))
            .OrderByDescending(r => r.CreatedAt).ToListAsync();
    }

    public async Task AddAsync(Review review)
    {
        await _db.Reviews.AddAsync(review);
    }

    public async Task SaveChangesAsync()
    {
        await _db.SaveChangesAsync();
    }
}