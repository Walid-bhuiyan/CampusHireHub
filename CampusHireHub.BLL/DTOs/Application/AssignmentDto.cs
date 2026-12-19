namespace CampusHireHub.BLL.DTOs.Application
{
    public class AssignmentDto
    {
        public int Id { get; set; }
        public int TaskId { get; set; }
        public string TaskTitle { get; set; } = string.Empty;
        public int WorkerId { get; set; }
        public string WorkerName { get; set; } = string.Empty;
        public int ApplicationId { get; set; }
        public decimal AgreedPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime? EndedAt { get; set; }
        public string? EndNote { get; set; }
    }
}
