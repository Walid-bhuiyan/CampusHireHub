using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedAssignmentStatus : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string status = value.ToString()!;
            if (status != "Active" && status != "Completed" && status != "Abandoned" && status != "Cancelled")
            {
                return new ValidationResult(ErrorMessage ?? "Status should be in (Active/Completed/Abandoned/Cancelled)");
            }
        }
        return ValidationResult.Success;
    }
}

public class ValidEndedAt : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var assignment = (TaskAssignment)validationContext.ObjectInstance;
        var endedAt = (DateTime?)value;

        if (assignment.Status == "Active" && endedAt != null)
        {
            return new ValidationResult(ErrorMessage ?? "Active assignment can not have end date");
        }
        if (assignment.Status != "Active" && endedAt == null)
        {
            return new ValidationResult(ErrorMessage ?? "End date is required when assignment is not active");
        }
        if (endedAt != null && endedAt < assignment.StartedAt)
        {
            return new ValidationResult(ErrorMessage ?? "End date can not be before start date");
        }
        return ValidationResult.Success;
    }
}

[Table("TaskAssignments")]
[Index(nameof(ApplicationId), IsUnique = true)]
[Index(nameof(WorkerId))]
[Index(nameof(TaskId))]
public class TaskAssignment
{
    [Key]
    public int Id { get; set; }

    public int TaskId { get; set; }

    public int WorkerId { get; set; }

    public int ApplicationId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 99999999, ErrorMessage = "Agreed price can not be negative")]
    public decimal AgreedPrice { get; private set; }

    [Required]
    [MaxLength(20)]
    [AllowedAssignmentStatus()]
    public string Status { get; set; } = "Active";

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    [ValidEndedAt()]
    public DateTime? EndedAt { get; set; }

    [MaxLength(500)]
    public string? EndNote { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(TaskId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskItem Task { get; set; } = null!;

    [ForeignKey(nameof(WorkerId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User Worker { get; set; } = null!;

    [ForeignKey(nameof(ApplicationId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskApplication Application { get; set; } = null!;

    public static TaskAssignment FromApplication(TaskApplication application)
    {
        var now = DateTime.UtcNow;
        return new TaskAssignment
        {
            TaskId = application.TaskId,
            WorkerId = application.ApplicantId,
            ApplicationId = application.Id,
            AgreedPrice = application.ProposedPrice,
            Status = "Active",
            StartedAt = now,
            UpdatedAt = now
        };
    }
}