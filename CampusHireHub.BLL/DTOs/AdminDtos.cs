using System;
using System.Collections.Generic;
using System.Text;


namespace CampusHireHub.BLL.DTOs
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }

        public int TotalTasks { get; set; }

        public int PendingReports { get; set; }

        public int TotalReports { get; set; }
    }

    public class AdminUserResponseDto
    {
        public string Id { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public bool IsBlocked { get; set; }
    }

    public class AdminTaskResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public bool IsHidden { get; set; }
    }

    public class AdminActionLogResponseDto
    {
        public int Id { get; set; }

        public string AdminId { get; set; } = string.Empty;

        public string ActionType { get; set; } = string.Empty;

        public string TargetType { get; set; } = string.Empty;

        public string TargetId { get; set; } = string.Empty;

        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
