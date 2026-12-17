using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CampusHireHub.DAL.Model;

[Table("RefreshTokens")]
public class RefreshToken
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public int UserId { get; set; }

    [Required]
    [Column(TypeName = "char(64)")]
    [MaxLength(64)]
    public string TokenHash { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    [Column(TypeName = "varchar(45)")]
    [MaxLength(45)]
    public string? CreatedByIp { get; set; }

    public DateTime? RevokedAt { get; set; }

    [ForeignKey(nameof(ReplacedByToken))]
    public int? ReplacedByTokenId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;

    public RefreshToken? ReplacedByToken { get; set; }
}
