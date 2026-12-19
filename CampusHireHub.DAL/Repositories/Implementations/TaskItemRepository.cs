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
    }
}
