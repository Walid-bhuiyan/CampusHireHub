using System;
using System.Collections.Generic;
using System.Text;

namespace CampusHireHub.DAL.Model
{
            public class Notification
        {
            public int Id { get; set; }

            public string UserId { get; set; } = string.Empty;

            public string Title { get; set; } = string.Empty;

            public string Message { get; set; } = string.Empty;

            public string Type { get; set; } = string.Empty;

            public string? RelatedEntityType { get; set; }

            public int? RelatedEntityId { get; set; }

            public bool IsRead { get; set; } = false;

            public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

            public DateTime? ReadAt { get; set; }
        }
    }

   
