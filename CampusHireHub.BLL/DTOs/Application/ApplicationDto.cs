namespace CampusHireHub.BLL.DTOs.Application
{
    public class ApplicationDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int ApplicantId { get; set; }
        public string ApplicantName { get; set; } = string.Empty;
        public string CoverMessage { get; set; } = string.Empty;
        public decimal ProposedPrice { get; set; }
        public int? EstimatedDays { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? RejectReason { get; set; }
        public string? WithdrawReason { get; set; }
        public DateTime? DecidedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
