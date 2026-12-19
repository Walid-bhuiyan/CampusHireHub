using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Auth
{
    public class MustBeTrue : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is bool accepted && accepted)
            {
                return ValidationResult.Success;
            }
            return new ValidationResult(ErrorMessage ?? "This field must be accepted");
        }
    }

    public class OtpFormat : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value != null)
            {
                string code = value.ToString()!.Trim();
                if (code.Length != 6 || !code.All(char.IsDigit))
                {
                    return new ValidationResult(ErrorMessage ?? "OTP must be 6 digits");
                }
            }
            return ValidationResult.Success;
        }
    }

    public static class PasswordRule
    {
        // same rule sir used: small, capital, number, special char and at least 8 chars
        public const string Pattern = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[@$!%*?&#]).{8,64}$";
        public const string Message = "Password must be 8-64 characters and contain upper case, lower case, number and special character (@$!%*?&#)";
    }
}
