using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs;

public class UpdateProfileDto
{
    [Required]
    [StringLength(150, MinimumLength = 2)]
    public string University { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Department { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? StudentId { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    public string? PhoneNumber { get; set; }
}