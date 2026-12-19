using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class TaskApplicationRepository : ITaskApplicationRepository
    {
        private readonly AppDbContext _db;

        public TaskApplicationRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<TaskApplication?> GetByIdAsync(int id)
        {
            return await _db.TaskApplications
                .Include(a => a.Task)
                .Include(a => a.Applicant)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<TaskApplication>> GetByTaskAsync(int taskId)
        {
            return await _db.TaskApplications
                .Include(a => a.Task)
                .Include(a => a.Applicant)
                .Where(a => a.TaskId == taskId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<TaskApplication>> GetByApplicantAsync(int applicantId)
        {
            return await _db.TaskApplications
                .Include(a => a.Task)
                .Include(a => a.Applicant)
                .Where(a => a.ApplicantId == applicantId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        // one user can have only one Pending/Accepted application per task
        public async Task<bool> HasOpenApplicationAsync(int taskId, int applicantId)
        {
            return await _db.TaskApplications.AnyAsync(a => a.TaskId == taskId && a.ApplicantId == applicantId
                && (a.Status == "Pending" || a.Status == "Accepted"));
        }

        public async Task<bool> TaskHasAcceptedApplicationAsync(int taskId)
        {
            return await _db.TaskApplications.AnyAsync(a => a.TaskId == taskId && a.Status == "Accepted");
        }

        public async Task AddAsync(TaskApplication application)
        {
            await _db.TaskApplications.AddAsync(application);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(TaskApplication application)
        {
            _db.Entry(application).State = EntityState.Modified;
            await _db.SaveChangesAsync();
        }

        // accept = application Accepted + other pending ones Rejected + new assignment + task InProgress
        // everything in one transaction so we never end up half done
        public async Task<TaskAssignment> AcceptAsync(TaskApplication application)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            var now = DateTime.UtcNow;

            application.Status = "Accepted";
            application.DecidedAt = now;
            application.UpdatedAt = now;

            var others = await _db.TaskApplications
                .Where(a => a.TaskId == application.TaskId && a.Id != application.Id && a.Status == "Pending")
                .ToListAsync();

            foreach (var other in others)
            {
                other.Status = "Rejected";
                other.RejectReason = "Another applicant was selected for this task";
                other.DecidedAt = now;
                other.UpdatedAt = now;
            }

            var assignment = TaskAssignment.FromApplication(application);
            await _db.TaskAssignments.AddAsync(assignment);

            application.Task.Status = "InProgress";
            application.Task.UpdatedAt = now;

            // TaskItem has RowVersion, so if someone changed the task at the same time
            // this throws DbUpdateConcurrencyException and nothing is saved
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();

            return assignment;
        }
    }
}
