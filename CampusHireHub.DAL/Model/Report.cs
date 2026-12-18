using System;
using System.Collections.Generic;
using System.Text;


    namespace CampusHireHub.DAL.Model
    {
        public class Report
        {
            public int Id { get; set; }

            public int ReporterId { get; set; } 

            public int? ReportedUserId { get; set; }

            public int? TaskItemId { get; set; }

            public int? ReviewId { get; set; }

            public string Reason { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public string Status { get; set; } = "Pending";

            public string? AdminNote { get; set; }

            public int? ResolvedById { get; set; }

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? ResolvedAt { get; set; }
        }
    }

   