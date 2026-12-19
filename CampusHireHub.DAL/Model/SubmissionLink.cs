using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

[Table("SubmissionLinks")]
public class SubmissionLink
{
    [Key]
    public int Id { get; set; }

    public int SubmissionId { get; set; }

    [Required]
    [MaxLength(500)]
    [Url]
    public string Url { get; set; } = string.Empty;

    [ForeignKey(nameof(SubmissionId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Submission Submission { get; set; } = null!;
}