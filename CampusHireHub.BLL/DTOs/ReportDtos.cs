using System;
using System.Collections.Generic;
using System.Text;


namespace CampusHireHub.BLL.DTOs
{
    public class CreateReportDto
    {
        public string? ReportedUserId { get; set; }

        public int? TaskItemId { get; set; }

        public int? ReviewId { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }

    public class ReportResponseDto
    {
        public int Id { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? AdminNote { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }

    public class ResolveReportDto
    {
        public string? AdminNote { get; set; }
    }
}
