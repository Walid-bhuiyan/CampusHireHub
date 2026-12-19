using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedApplicationStatus : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string status = value.ToString()!;
            if (status != "Pending" && status != "Accepted" && status != "Rejected"
                && status != "Withdrawn" && status != "Abandoned")
            {
                return new ValidationResult(ErrorMessage ?? "Status should be in (Pending/Accepted/Rejected/Withdrawn/Abandoned)");
            }
        }
        return ValidationResult.Success;
    }
}

[Table("TaskApplications")]
[Index(nameof(TaskId), nameof(ApplicantId))]
[Index(nameof(Status))]
public class TaskApplication
{
    [Key]
    public int Id { get; set; }

    public int TaskId { get; set; }

    public int ApplicantId { get; set; }

    [Required(ErrorMessage = "Cover message is required")]
    [MaxLength(1000)]
    public string CoverMessage { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 99999999, ErrorMessage = "Proposed price can not be negative")]
    public decimal ProposedPrice { get; set; }

    [Range(1, 365, ErrorMessage = "Estimated days must be between 1 and 365")]
    public int? EstimatedDays { get; set; }

    [Required]
    [MaxLength(20)]
    [AllowedApplicationStatus()]
    public string Status { get; set; } = "Pending";

    [MaxLength(500)]
    public string? RejectReason { get; set; }

    [MaxLength(500)]
    public string? WithdrawReason { get; set; }

    public DateTime? DecidedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(TaskId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskItem Task { get; set; } = null!;

    [ForeignKey(nameof(ApplicantId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User Applicant { get; set; } = null!;

    public TaskAssignment? Assignment { get; set; }
}