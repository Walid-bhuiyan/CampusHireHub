using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs;

public class RevisionRequestDto
{
    [Required(ErrorMessage = "Revision reason is required")]
    [StringLength(1000, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 1000 characters")]
    public string Reason { get; set; } = string.Empty;
}
