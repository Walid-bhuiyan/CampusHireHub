using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface ITaskItemRepository
    {
        Task<TaskItem?> GetByIdAsync(int id);
        Task<bool> AnyTaskForCategoryAsync(int categoryId);
    }
}
