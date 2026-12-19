using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<bool> AnyTaskForCategoryAsync(int categoryId);
        Task<TaskItem?> GetDetailAsync(int id);
        Task<(List<TaskItem> Items, int TotalCount)> SearchOpenAsync(string? search, int? categoryId, decimal? minBudget,
            decimal? maxBudget, DateTime? deadlineBefore, int? skillId, string? sortBy, int page, int pageSize);
        Task<List<TaskItem>> GetByPosterAsync(int posterId);
        Task<List<TaskItem>> GetByWorkerAsync(int workerId);
        Task AddAsync(TaskItem task);
        Task SaveChangesAsync();
        Task CancelAsync(TaskItem task, string reason);
        Task<int> ExpireOverdueAsync();
        Task<List<TaskItem>> GetAllForAdminAsync(string? status);
    }
}
