using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

[Table("AdminActionLogs")]
public class AdminActionLog
{
    [Key]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Admin))]
    public int AdminId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string TargetType { get; set; } = string.Empty;

    public int TargetId { get; set; }

    [MaxLength(1000)]
    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User? Admin { get; set; }
}
