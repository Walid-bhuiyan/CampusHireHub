using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

[Table("Notifications")]
[Index(nameof(UserId), nameof(IsRead))]
public class Notification
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string Message { get; set; } = string.Empty;

    [MaxLength(40)]
    [AllowedNotificationType]
    public string Type { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? RelatedEntityType { get; set; }

    public int? RelatedEntityId { get; set; }

    public bool IsRead { get; set; } = false;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User? User { get; set; }
}

public class AllowedNotificationTypeAttribute : ValidationAttribute
{
    private static readonly string[] AllowedTypes =
 {
    "Welcome",
    "ApplicationReceived",
    "ApplicationAccepted",
    "ApplicationRejected",
    "WorkSubmitted",
    "RevisionRequested",
    "SubmissionApproved",
    "TaskCancelled",
    "TaskExpired",
    "ReviewReceived",
    "ReportResolved",
    "AccountBlocked",
    "AccountUnblocked"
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
