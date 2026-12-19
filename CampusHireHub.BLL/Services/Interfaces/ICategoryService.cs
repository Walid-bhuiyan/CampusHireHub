using CampusHireHub.BLL.DTOs.Category;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDto>> GetActiveAsync();
        Task<List<CategoryDto>> GetAllAsync();
        Task<CategoryDto?> GetByIdAsync(int id);
        Task<CategoryDto> CreateAsync(CreateCategoryDto dto);
        Task<CategoryDto> UpdateAsync(int id, CreateCategoryDto dto);
        Task<string> DeleteAsync(int id);
        Task<CategoryDto> ActivateAsync(int id);
    }
}
