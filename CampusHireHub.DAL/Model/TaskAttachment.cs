using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

[Table("TaskAttachments")]
public class TaskAttachment
{
    [Key]
    public int Id { get; set; }

    public int TaskId { get; set; }

    [Required(ErrorMessage = "File name is required")]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Stored path is required")]
    [MaxLength(400)]
    public string StoredPath { get; set; } = string.Empty;

    [Required(ErrorMessage = "Content type is required")]
    [MaxLength(100)]
    public string ContentType { get; set; } = string.Empty;

    [Range(1, 10485760, ErrorMessage = "File size must be between 1 byte and 10 MB")]
    public long SizeBytes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(TaskId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskItem Task { get; set; } = null!;
}
