using System;
using System.Collections.Generic;
using System.Text;


namespace CampusHireHub.DAL.Model
{
    public class AdminActionLog
    {
        public int Id { get; set; }

        public string AdminId { get; set; } = string.Empty;

        public string ActionType { get; set; } = string.Empty;

        public string TargetType { get; set; } = string.Empty;

        public string TargetId { get; set; } = string.Empty;

        public string? Details { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
