using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Auth
{
    public class VerifyOtpDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "OTP is required")]
        [OtpFormat()]
        public string Code { get; set; } = string.Empty;
    }
}
