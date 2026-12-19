namespace CampusHireHub.BLL.DTOs;

public class ProfileResponseDto
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string University { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public string? StudentId { get; set; }

    public string? Bio { get; set; }

    public string? PhoneNumber { get; set; }

    public string? ProfilePictureUrl { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}