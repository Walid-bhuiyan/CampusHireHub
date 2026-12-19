using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedSubmissionStatus : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || value.ToString() is "Pending" or "Approved" or "RevisionRequested")
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? "Status should be Pending, Approved or RevisionRequested");
    }
}

[Table("Submissions")]
[Index(nameof(AssignmentId), nameof(VersionNo), IsUnique = true)]
public class Submission
{
    [Key]
    public int Id { get; set; }

    public int AssignmentId { get; set; }

    [Range(1, 4)]
    public int VersionNo { get; set; }

    [Required]
    [MaxLength(2000)]
    public string Note { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    [AllowedSubmissionStatus()]
    public string Status { get; set; } = "Pending";

    [MaxLength(1000)]
    public string? RevisionReason { get; set; }

    public bool IsAutoApproved { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(AssignmentId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskAssignment Assignment { get; set; } = null!;

    public ICollection<SubmissionFile> Files { get; set; } = new List<SubmissionFile>();
    public ICollection<SubmissionLink> Links { get; set; } = new List<SubmissionLink>();
}