using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Task
{
    public class CancelTaskDto
    {
        [Required(ErrorMessage = "Cancel reason is required")]
        [MinLength(5, ErrorMessage = "Cancel reason must be at least 5 characters")]
        [MaxLength(500, ErrorMessage = "Cancel reason can not be more than 500 characters")]
        public string Reason { get; set; } = string.Empty;
    }
}
