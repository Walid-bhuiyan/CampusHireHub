using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class BdPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value, ValidationContext validationContext)
    {
        if (value == null)
            return ValidationResult.Success;

        string phone = value.ToString()!;

        if (phone.Length != 11 ||
            !phone.StartsWith("01") ||
            !phone.All(char.IsDigit))
        {
            return new ValidationResult(
                "Phone number must start with 01 and contain 11 digits.");
        }

        return ValidationResult.Success;
    }
}

[Table("Profiles")]
[Index(nameof(UserId), IsUnique = true)]
public class Profile
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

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

    [Column(TypeName = "varchar(11)")]
    [BdPhone()]
    public string? PhoneNumber { get; set; }

    [MaxLength(300)]
    public string? ProfilePictureUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User User { get; set; } = null!;
}