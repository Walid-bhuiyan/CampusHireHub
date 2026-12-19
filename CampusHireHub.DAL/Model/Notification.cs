
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

[Table("Notifications")]
public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [AllowedNotificationType]
    public string Type { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? RelatedEntityType { get; set; }

    public int? RelatedEntityId { get; set; }

    public bool IsRead { get; set; } = false;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }

    public User? User { get; set; }
}

public class AllowedNotificationTypeAttribute : ValidationAttribute
{
    private static readonly string[] AllowedTypes =
    {
        "Report",
        "Application",
        "Assignment",
        "Submission",
        "Review",
        "Task"
    };

    public override bool IsValid(object? value)
    {
        if (value == null)
            return false;

        return value is string type &&
               Array.Exists(
                   AllowedTypes,
                   allowed => string.Equals(
                       allowed,
                       type.Trim(),
                       StringComparison.OrdinalIgnoreCase));
    }
}
