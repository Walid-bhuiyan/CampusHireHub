using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Model;

[Table("TaskSkills")]
[PrimaryKey(nameof(TaskId), nameof(SkillId))]
public class TaskSkill
{
    public int TaskId { get; set; }

    public int SkillId { get; set; }

    [ForeignKey(nameof(TaskId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public TaskItem Task { get; set; } = null!;

    [ForeignKey(nameof(SkillId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Skill Skill { get; set; } = null!;
}
