using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class TaskAttachmentRepository : ITaskAttachmentRepository
    {
        private readonly AppDbContext _db;

        public TaskAttachmentRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<TaskAttachment?> GetByIdAsync(int id)
        {
            return await _db.TaskAttachments.FindAsync(id);
        }

        public async Task<TaskAttachment?> GetByIdAndTaskAsync(int id, int taskId)
        {
            return await _db.TaskAttachments
                .FirstOrDefaultAsync(a => a.Id == id && a.TaskId == taskId);
        }

        public async Task<List<TaskAttachment>> GetByTaskAsync(int taskId)
        {
            return await _db.TaskAttachments
                .Where(a => a.TaskId == taskId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();
        }

        public async Task<int> CountByTaskAsync(int taskId)
        {
            return await _db.TaskAttachments.CountAsync(a => a.TaskId == taskId);
        }

        public async Task AddAsync(TaskAttachment attachment)
        {
            await _db.TaskAttachments.AddAsync(attachment);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskAttachment attachment)
        {
            _db.TaskAttachments.Remove(attachment);
            await _db.SaveChangesAsync();
        }
    }
}
