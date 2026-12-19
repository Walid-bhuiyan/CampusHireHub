using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

public class AllowedReviewDirection : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || value.ToString() is "PosterToWorker" or "WorkerToPoster")
            return ValidationResult.Success;

        return new ValidationResult(ErrorMessage ?? "Direction should be PosterToWorker or WorkerToPoster");
    }
}

[Table("Reviews")]
[Index(nameof(AssignmentId), nameof(Direction), IsUnique = true)]
public class Review
{
    [Key]
    public int Id { get; set; }

    public int AssignmentId { get; set; }

    [Required]
    [MaxLength(20)]
    [AllowedReviewDirection()]
    public string Direction { get; set; } = string.Empty;

    [Range(1, 5)]
    public byte Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }

    public bool IsHidden { get; set; }
    public DateTime? EditedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(AssignmentId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskAssignment Assignment { get; set; } = null!;
}