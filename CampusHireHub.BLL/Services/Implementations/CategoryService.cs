using AutoMapper;
using CampusHireHub.BLL.DTOs.Category;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITaskItemRepository _taskRepo;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepo, ITaskItemRepository taskRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _taskRepo = taskRepo;
            _mapper = mapper;
        }

        public async Task<List<CategoryDto>> GetActiveAsync()
        {
            var categories = await _categoryRepo.GetActiveAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<List<CategoryDto>> GetAllAsync()
        {
            var categories = await _categoryRepo.GetAllAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return null;
            }
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
        {
            var name = dto.Name.Trim();
            if (await _categoryRepo.NameExistsAsync(name, null))
            {
                throw AppException.Conflict("A category with this name already exists");
            }

            var category = new Category
            {
                Name = name,
                Description = dto.Description?.Trim(),
                IconName = dto.IconName?.Trim(),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _categoryRepo.AddAsync(category);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<CategoryDto> UpdateAsync(int id, CreateCategoryDto dto)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                throw AppException.NotFound("Category not found");
            }

            var name = dto.Name.Trim();
            if (await _categoryRepo.NameExistsAsync(name, id))
            {
                throw AppException.Conflict("A category with this name already exists");
            }

            category.Name = name;
            category.Description = dto.Description?.Trim();
            category.IconName = dto.IconName?.Trim();
            category.UpdatedAt = DateTime.UtcNow;

            _categoryRepo.Update(category);
            return _mapper.Map<CategoryDto>(category);
        }

        public async Task<string> DeleteAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                throw AppException.NotFound("Category not found");
            }

            var hasTasks = await _taskRepo.AnyTaskForCategoryAsync(category.Id);
            if (hasTasks)
            {
                category.IsActive = false;
                category.UpdatedAt = DateTime.UtcNow;
                _categoryRepo.Update(category);
                return "Category was deactivated because tasks use it";
            }

            _categoryRepo.Delete(category);
            return "Category deleted";
        }

        public async Task<CategoryDto> ActivateAsync(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                throw AppException.NotFound("Category not found");
            }

            category.IsActive = true;
            category.UpdatedAt = DateTime.UtcNow;
            _categoryRepo.Update(category);
            return _mapper.Map<CategoryDto>(category);
        }
    }
}
