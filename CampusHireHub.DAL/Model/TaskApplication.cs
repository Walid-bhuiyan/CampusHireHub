using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

[Table("TaskApplications")]
public class TaskApplication
{
    [Key]
    public int Id { get; set; }

    public int TaskId { get; set; }

    [ForeignKey(nameof(Applicant))]
    public int ApplicantId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string CoverMessage { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10,2)")]
    public decimal ProposedPrice { get; set; }

    public int? EstimatedDays { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = "Pending";

    [MaxLength(500)]
    public string? RejectReason { get; set; }

    [MaxLength(500)]
    public string? WithdrawReason { get; set; }

    public DateTime? DecidedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public User Applicant { get; set; } = null!;

    public TaskAssignment? Assignment { get; set; }
}
