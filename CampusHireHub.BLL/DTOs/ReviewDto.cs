namespace CampusHireHub.BLL.DTOs;

public class ReviewDto
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public string Direction { get; set; } = string.Empty;
    public byte Rating { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }
}