using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs;

public class DeleteAccountDto
{
    [Required(ErrorMessage = "Password is required")]
    public string Password { get; set; } = string.Empty;
}
