using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Application
{
    public class CreateApplicationDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Valid task id is required")]
        public int TaskId { get; set; }

        [Required(ErrorMessage = "Cover message is required")]
        [StringLength(1000, MinimumLength = 20, ErrorMessage = "Cover message must be between 20 and 1000 characters")]
        public string CoverMessage { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "100000", ErrorMessage = "Proposed price must be between 0 and 100000")]
        public decimal ProposedPrice { get; set; }

        [Range(1, 365, ErrorMessage = "Estimated days must be between 1 and 365")]
        public int? EstimatedDays { get; set; }
    }
}
