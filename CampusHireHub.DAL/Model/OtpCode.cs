using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

public class AllowedOtpPurpose : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string purpose = value.ToString()!;
            if (purpose != "EmailVerify" && purpose != "PasswordReset")
            {
                return new ValidationResult(ErrorMessage ?? "Purpose should be in (EmailVerify/PasswordReset)");
            }
        }
        return ValidationResult.Success;
    }
}

[Table("OtpCodes")]
public class OtpCode
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [Required]
    [MaxLength(20)]
    [AllowedOtpPurpose()]
    public string Purpose { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string CodeHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    [Range(0, 5, ErrorMessage = "Attempt count must be between 0 and 5")]
    public int AttemptCount { get; set; }

    public DateTime? UsedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UserId))]
    public User User { get; set; } = null!;
}