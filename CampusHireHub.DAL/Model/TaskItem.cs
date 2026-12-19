using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedTaskStatus : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            string status = value.ToString()!;
            if (status != "Open" && status != "InProgress" && status != "Submitted"
                && status != "Completed" && status != "Cancelled" && status != "Expired")
            {
                return new ValidationResult(ErrorMessage ?? "Status should be in (Open/InProgress/Submitted/Completed/Cancelled/Expired)");
            }
        }
        return ValidationResult.Success;
    }
}

public class FutureDate : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            var date = (DateTime)value;
            if (date <= DateTime.UtcNow)
            {
                return new ValidationResult(ErrorMessage ?? "Deadline must be a future date");
            }
        }
        return ValidationResult.Success;
    }
}

[Table("TaskItems")]
[Index(nameof(Status))]
[Index(nameof(CategoryId))]
[Index(nameof(Deadline))]
[Index(nameof(PosterId))]
public class TaskItem
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(150, MinimumLength = 10)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [StringLength(5000, MinimumLength = 30)]
    public string Description { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    public int PosterId { get; set; }

    public int? RepostedFromTaskId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0, 100000, ErrorMessage = "Budget must be between 0 and 100000")]
    public decimal Budget { get; set; }

    [FutureDate()]
    public DateTime Deadline { get; set; }

    [Required]
    [MaxLength(20)]
    [AllowedTaskStatus()]
    public string Status { get; set; } = "Open";

    public DateTime? CompletedAt { get; set; }

    [MaxLength(500)]
    public string? CancelReason { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(CategoryId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Category Category { get; set; } = null!;

    [ForeignKey(nameof(PosterId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User Poster { get; set; } = null!;

    [ForeignKey(nameof(RepostedFromTaskId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskItem? RepostedFromTask { get; set; }

    public ICollection<TaskApplication> Applications { get; set; } = new List<TaskApplication>();
    public ICollection<TaskAssignment> Assignments { get; set; } = new List<TaskAssignment>();
    public ICollection<TaskSkill> TaskSkills { get; set; } = new List<TaskSkill>();
    public ICollection<TaskAttachment> Attachments { get; set; } = new List<TaskAttachment>();
}
