using System;
using System.Collections.Generic;
using System.Text;


namespace CampusHireHub.BLL.DTOs
{
    public class NotificationResponseDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public string? RelatedEntityType { get; set; }

        public int? RelatedEntityId { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReadAt { get; set; }
    }

    public class UnreadNotificationCountDto
    {
        public int Count { get; set; }
    }
}

