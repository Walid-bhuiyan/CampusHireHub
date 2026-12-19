using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class TaskAssignmentRepository : ITaskAssignmentRepository
    {
        private readonly AppDbContext _db;

        public TaskAssignmentRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<TaskAssignment?> GetByIdAsync(int id)
        {
            return await _db.TaskAssignments
                .Include(a => a.Task)
                .Include(a => a.Worker)
                .Include(a => a.Application)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<TaskAssignment>> GetByWorkerAsync(int workerId)
        {
            return await _db.TaskAssignments
                .Include(a => a.Task)
                .Include(a => a.Worker)
                .Where(a => a.WorkerId == workerId)
                .OrderByDescending(a => a.StartedAt)
                .ToListAsync();
        }

        public async Task<List<TaskAssignment>> GetByTaskAsync(int taskId)
        {
            return await _db.TaskAssignments
                .Include(a => a.Task)
                .Include(a => a.Worker)
                .Where(a => a.TaskId == taskId)
                .OrderByDescending(a => a.StartedAt)
                .ToListAsync();
        }

        public async Task<List<TaskAssignment>> GetByPosterAsync(int posterId)
        {
            return await _db.TaskAssignments
                .Include(a => a.Task)
                .Include(a => a.Worker)
                .Where(a => a.Task.PosterId == posterId)
                .OrderByDescending(a => a.StartedAt)
                .ToListAsync();
        }

        // used for Abandon (by worker) and Cancel (by poster)
        // assignment ends, its application is closed and the task is open again for others
        public async Task EndAsync(TaskAssignment assignment, string status, string? note)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            var now = DateTime.UtcNow;

            assignment.Status = status;
            assignment.EndedAt = now;
            assignment.EndNote = note;
            assignment.UpdatedAt = now;

            if (status == "Abandoned")
            {
                assignment.Application.Status = "Abandoned";
            }
            else
            {
                assignment.Application.Status = "Rejected";
                assignment.Application.RejectReason = note ?? "Assignment was cancelled by the task poster";
            }
            assignment.Application.UpdatedAt = now;

            // if the deadline is already over nobody can apply again, so mark it Expired
            assignment.Task.Status = assignment.Task.Deadline > now ? "Open" : "Expired";
            assignment.Task.UpdatedAt = now;

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
    }
}
