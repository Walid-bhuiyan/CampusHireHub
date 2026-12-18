namespace CampusHireHub.BLL.DTOs;

public class PublicProfileDto
{
    public int UserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string University { get; set; } = string.Empty;

    public string? Bio { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public List<SkillResponseDto> Skills { get; set; } = new();

    public double AverageRating { get; set; }

    public int ReviewCount { get; set; }

    public int CompletedTaskCount { get; set; }
}