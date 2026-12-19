using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Category
{
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Category name is required")]
        [MinLength(2, ErrorMessage = "Category name must be at least 2 characters")]
        [MaxLength(50, ErrorMessage = "Category name can not be more than 50 characters")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200, ErrorMessage = "Description can not be more than 200 characters")]
        public string? Description { get; set; }

        [MaxLength(50, ErrorMessage = "Icon name can not be more than 50 characters")]
        public string? IconName { get; set; }
    }
}
