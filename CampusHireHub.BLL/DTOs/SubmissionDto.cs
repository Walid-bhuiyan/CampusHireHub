namespace CampusHireHub.BLL.DTOs;

public class SubmissionDto
{
    public int Id { get; set; }
    public int AssignmentId { get; set; }
    public int VersionNo { get; set; }
    public string Note { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? RevisionReason { get; set; }
    public bool IsAutoApproved { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<SubmissionFileDto> Files { get; set; } = new();
    public List<string> Links { get; set; } = new();
}

public class SubmissionFileDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long SizeBytes { get; set; }
}