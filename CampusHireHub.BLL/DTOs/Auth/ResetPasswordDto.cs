using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Auth
{
    public class ResetPasswordDto
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "OTP is required")]
        [OtpFormat()]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "New password is required")]
        [RegularExpression(PasswordRule.Pattern, ErrorMessage = PasswordRule.Message)]
        public string NewPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirm password is required")]
        [Compare(nameof(NewPassword), ErrorMessage = "Password and confirm password do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
