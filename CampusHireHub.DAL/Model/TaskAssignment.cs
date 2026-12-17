using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

[Table("TaskAssignments")]
public class TaskAssignment
{
    [Key]
    public int Id { get; set; }

    public int TaskId { get; set; }

    public int WorkerId { get; set; }

    public int ApplicationId { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal AgreedPrice { get; private set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Active";

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    public DateTime? EndedAt { get; set; }

    [MaxLength(500)]
    public string? EndNote { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User Worker { get; set; } = null!;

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
