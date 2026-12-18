using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedRole : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string role = value.ToString()!;
            if (role != "User" && role != "Admin")
            {
                return new ValidationResult(ErrorMessage ?? "Role should be in (User/Admin)");
            }
        }
        return ValidationResult.Success;
    }
}

[Table("Users")]
[Index(nameof(Email), IsUnique = true)]
public class User
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Full name is required")]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(10)]
    [AllowedRole()]
    public string Role { get; set; } = "User";

    public bool IsEmailVerified { get; set; }

    public DateTime TermsAcceptedAt { get; set; }

    public bool IsBlocked { get; set; }

    [MaxLength(500)]
    public string? BlockReason { get; set; }

    public DateTime? BlockedAt { get; set; }

    public int FailedLoginCount { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<OtpCode> OtpCodes { get; set; } = new List<OtpCode>();
    public ICollection<TaskApplication> Applications { get; set; } = new List<TaskApplication>();
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
}