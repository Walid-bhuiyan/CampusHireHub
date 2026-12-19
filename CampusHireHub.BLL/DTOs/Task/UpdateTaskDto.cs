using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Task
{
    public class UpdateTaskDto
    {
        [Required(ErrorMessage = "Title is required")]
        [MinLength(10, ErrorMessage = "Title must be at least 10 characters")]
        [MaxLength(150, ErrorMessage = "Title can not be more than 150 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        [MinLength(30, ErrorMessage = "Description must be at least 30 characters")]
        [MaxLength(5000, ErrorMessage = "Description can not be more than 5000 characters")]
        public string Description { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Category is required")]
        public int CategoryId { get; set; }

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "Budget must be between 0 and 100000")]
        public decimal Budget { get; set; }

        [Required(ErrorMessage = "Deadline is required")]
        public DateTime Deadline { get; set; }

        [MaxLength(10, ErrorMessage = "You can select at most 10 skills")]
        public List<int> SkillIds { get; set; } = new();
    }
}
