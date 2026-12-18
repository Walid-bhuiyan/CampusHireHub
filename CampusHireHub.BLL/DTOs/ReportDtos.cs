using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs
{
    public class CreateReportDto
    {
        public int? ReportedUserId { get; set; }

        public int? TaskItemId { get; set; }

        public int? ReviewId { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        [MaxLength(100, ErrorMessage = "Reason cannot exceed 100 characters.")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required.")]
        [MinLength(10, ErrorMessage = "Description must be at least 10 characters.")]
        [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters.")]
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
        [MaxLength(500, ErrorMessage = "Admin note cannot exceed 500 characters.")]
        public string? AdminNote { get; set; }
    }
}
