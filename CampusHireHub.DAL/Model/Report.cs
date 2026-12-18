
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;


[ExactlyOneTarget]
[ValidResolve]
[Table("Reports")]

public class Report
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Reporter))]
    public int ReporterId { get; set; }

    public User? Reporter { get; set; }

    [ForeignKey(nameof(ReportedUser))]
    public int? ReportedUserId { get; set; }

    public User? ReportedUser { get; set; }

    public int? ReportedTaskId { get; set; }

    public int? ReportedReviewId { get; set; }

    [Required]
    [MaxLength(100)]
    [AllowedReportReason]
    public string Reason { get; set; } = string.Empty;

    [Required]
    [MaxLength(1000)]
    public string Details { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [AllowedReportStatus]
    public string Status { get; set; } = "Pending";

    [MaxLength(100)]
    [AllowedAdminAction]
    public string? AdminAction { get; set; }

    [MaxLength(500)]
    public string? AdminNote { get; set; }

    [ForeignKey(nameof(ResolvedBy))]
    public int? ResolvedById { get; set; }

    public User? ResolvedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}

public class AllowedReportReasonAttribute : ValidationAttribute
{
    private static readonly string[] AllowedReasons =
    {
        "Spam",
        "Harassment",
        "Inappropriate Content",
        "Fraud",
        "Fake Profile",
        "Scam",
        "Other"
    };

    public override bool IsValid(object? value)
    {
        return value is string reason &&
               Array.Exists(AllowedReasons, x =>
                   string.Equals(x, reason.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}

public class AllowedReportStatusAttribute : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is string status &&
               (status == "Pending" ||
                status == "Resolved" ||
                status == "Dismissed");
    }
}

public class AllowedAdminActionAttribute : ValidationAttribute
{
    private static readonly string[] AllowedActions =
    {
        "Warning",
        "Content Removed",
        "User Blocked",
        "Report Dismissed",
        "No Action"
    };

    public override bool IsValid(object? value)
    {
        if (value == null)
            return true;

        return value is string action &&
               Array.Exists(AllowedActions, x =>
                   string.Equals(x, action.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}

public class ExactlyOneTargetAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        var report = (Report)validationContext.ObjectInstance;

        int count = 0;

        if (report.ReportedUserId.HasValue) count++;
        if (report.ReportedTaskId.HasValue) count++;
        if (report.ReportedReviewId.HasValue) count++;

        return count == 1
            ? ValidationResult.Success
            : new ValidationResult(
                "A report must target exactly one user, task, or review.");
    }
}

public class ValidResolveAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        var report = (Report)validationContext.ObjectInstance;

        if (report.Status == "Pending")
        {
            if (report.AdminAction != null || report.ResolvedById.HasValue ||
                report.ResolvedAt.HasValue)
            {
                return new ValidationResult(
                    "Pending reports cannot have resolution information.");
            }

            return ValidationResult.Success;
        }

        if (report.Status == "Resolved" || report.Status == "Dismissed")
        {
            if (string.IsNullOrWhiteSpace(report.AdminAction) ||
                !report.ResolvedById.HasValue ||
                !report.ResolvedAt.HasValue)
            {
                return new ValidationResult(
                    "Resolved or dismissed reports require admin action, resolver, and resolution date.");
            }
        }

        return ValidationResult.Success;
    }
}
