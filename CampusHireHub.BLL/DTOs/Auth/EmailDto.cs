using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Auth
{
    // used for resend verification and forgot password
    public class EmailDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;
    }
}
