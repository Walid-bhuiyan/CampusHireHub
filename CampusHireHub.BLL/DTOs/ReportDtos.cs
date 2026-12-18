
using System;
using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs
{
    public class CreateReportDto
    {
        public int? ReportedUserId { get; set; }

        public int? ReportedTaskId { get; set; }

        public int? ReportedReviewId { get; set; }

        [Required(ErrorMessage = "Reason is required.")]
        [MaxLength(100, ErrorMessage = "Reason cannot exceed 100 characters.")]
        public string Reason { get; set; } = string.Empty;

        [Required(ErrorMessage = "Details are required.")]
        [MinLength(10, ErrorMessage = "Details must be at least 10 characters.")]
        [MaxLength(1000, ErrorMessage = "Details cannot exceed 1000 characters.")]
        public string Details { get; set; } = string.Empty;
    }

    public class ReportResponseDto
    {
        public int Id { get; set; }

        public string Reason { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public string? AdminAction { get; set; }

        public string? AdminNote { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ResolvedAt { get; set; }
    }

    public class ResolveReportDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string AdminAction { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? AdminNote { get; set; }
    }
}
