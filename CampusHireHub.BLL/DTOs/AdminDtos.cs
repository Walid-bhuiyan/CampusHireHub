
using System;

namespace CampusHireHub.BLL.DTOs
{
    public class AdminDashboardDto
    {
        public int TotalUsers { get; set; }
        public int NewUsers { get; set; }
        public int BlockedUsers { get; set; }
        public int PendingReports { get; set; }
        public int TotalReports { get; set; }
    }

    public class AdminUserResponseDto
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool IsBlocked { get; set; }
    }

    public class AdminUserDetailsDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsEmailVerified { get; set; }
        public bool IsBlocked { get; set; }
        public string? BlockReason { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? BlockedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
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
        public int AdminId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string TargetType { get; set; } = string.Empty;
        public int TargetId { get; set; }
        public string? Reason { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
