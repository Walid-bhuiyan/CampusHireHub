using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Application
{
    public class RequiredReasonDto
    {
        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 500 characters")]
        public string Reason { get; set; } = string.Empty;
    }
}
