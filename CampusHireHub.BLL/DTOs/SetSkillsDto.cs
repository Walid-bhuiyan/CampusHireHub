using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs;

public class SetSkillsDto
{
    [Required]
    public List<string> Skills { get; set; } = new();
}