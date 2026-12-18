using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

[Table("UserSkills")]
[PrimaryKey(nameof(UserId), nameof(SkillId))]
public class UserSkill
{
    public int UserId { get; set; }

    public int SkillId { get; set; }

    [ForeignKey(nameof(UserId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public User User { get; set; } = null!;

    [ForeignKey(nameof(SkillId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Skill Skill { get; set; } = null!;
}  