using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly AppDbContext _db;

        public TaskItemRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<TaskItem?> GetByIdAsync(int id)
        {
            return await _db.TaskItems.FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }

        public async Task<bool> AnyTaskForCategoryAsync(int categoryId)
        {
            return await _db.TaskItems.AnyAsync(t => t.CategoryId == categoryId && !t.IsDeleted);
        }

        public async Task<TaskItem?> GetDetailAsync(int id)
        {
            return await _db.TaskItems
                .Include(t => t.Category)
                .Include(t => t.Poster)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Include(t => t.Attachments)
                .Include(t => t.Applications)
                .Include(t => t.Assignments)
                .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
        }

        public async Task<(List<TaskItem> Items, int TotalCount)> SearchOpenAsync(string? search, int? categoryId,
            decimal? minBudget, decimal? maxBudget, DateTime? deadlineBefore, int? skillId, string? sortBy, int page, int pageSize)
        {
            var query = _db.TaskItems.AsNoTracking().Where(t => !t.IsDeleted && t.Status == "Open");

            if (!string.IsNullOrWhiteSpace(search))
            {
                string term = search.Trim();
                query = query.Where(t => t.Title.Contains(term) || t.Description.Contains(term));
            }
            if (categoryId.HasValue) query = query.Where(t => t.CategoryId == categoryId.Value);
            if (minBudget.HasValue) query = query.Where(t => t.Budget >= minBudget.Value);
            if (maxBudget.HasValue) query = query.Where(t => t.Budget <= maxBudget.Value);
            if (deadlineBefore.HasValue) query = query.Where(t => t.Deadline <= deadlineBefore.Value);
            if (skillId.HasValue) query = query.Where(t => t.TaskSkills.Any(ts => ts.SkillId == skillId.Value));

            query = sortBy switch
            {
                "budget_asc" => query.OrderBy(t => t.Budget),
                "budget_desc" => query.OrderByDescending(t => t.Budget),
                "deadline" => query.OrderBy(t => t.Deadline),
                _ => query.OrderByDescending(t => t.CreatedAt)
            };

            int total = await query.CountAsync();
            var items = await query
                .Include(t => t.Category)
                .Include(t => t.Poster)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, total);
        }

        public async Task<List<TaskItem>> GetByPosterAsync(int posterId)
        {
            return await _db.TaskItems.AsNoTracking()
                .Include(t => t.Category)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Where(t => t.PosterId == posterId && !t.IsDeleted)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<List<TaskItem>> GetByWorkerAsync(int workerId)
        {
            return await _db.TaskItems.AsNoTracking()
                .Include(t => t.Category)
                .Include(t => t.Poster)
                .Include(t => t.TaskSkills).ThenInclude(ts => ts.Skill)
                .Where(t => !t.IsDeleted && t.Assignments.Any(a => a.WorkerId == workerId
                    && (a.Status == "Active" || a.Status == "Completed")))
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(TaskItem task)
        {
            await _db.TaskItems.AddAsync(task);
            await _db.SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _db.SaveChangesAsync();
        }

        // task cancelled + active assignment cancelled + its application and all pending ones rejected
        public async Task CancelAsync(TaskItem task, string reason)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();
            var now = DateTime.UtcNow;

            task.Status = "Cancelled";
            task.CancelReason = reason;
            task.UpdatedAt = now;

            foreach (var assignment in task.Assignments.Where(a => a.Status == "Active"))
            {
                assignment.Status = "Cancelled";
                assignment.EndedAt = now;
                assignment.EndNote = reason;
                assignment.UpdatedAt = now;

                var accepted = task.Applications.FirstOrDefault(a => a.Id == assignment.ApplicationId);
                if (accepted != null)
                {
                    accepted.Status = "Rejected";
                    accepted.RejectReason = reason;
                    accepted.UpdatedAt = now;
                }
            }

            foreach (var app in task.Applications.Where(a => a.Status == "Pending"))
            {
                app.Status = "Rejected";
                app.RejectReason = "Task was cancelled";
                app.DecidedAt = now;
                app.UpdatedAt = now;
            }

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
        }

        public async Task<List<TaskItem>> GetAllForAdminAsync(string? status)
        {
            var query = _db.TaskItems.AsNoTracking()
                .Include(t => t.Category)
                .Include(t => t.Poster)
                .Where(t => !t.IsDeleted);
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(t => t.Status == status);
            }
            return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
        }

        // used by the background job: Open tasks after deadline become Expired
        public async Task<int> ExpireOverdueAsync()
        {
            var now = DateTime.UtcNow;
            var tasks = await _db.TaskItems
                .Include(t => t.Applications)
                .Where(t => t.Status == "Open" && t.Deadline <= now && !t.IsDeleted)
                .ToListAsync();

            foreach (var task in tasks)
            {
                task.Status = "Expired";
                task.UpdatedAt = now;
                foreach (var app in task.Applications.Where(a => a.Status == "Pending"))
                {
                    app.Status = "Rejected";
                    app.RejectReason = "Task deadline expired";
                    app.DecidedAt = now;
                    app.UpdatedAt = now;
                }
            }

            if (tasks.Count > 0)
            {
                await _db.SaveChangesAsync();
            }
            return tasks.Count;
        }
    }
}
