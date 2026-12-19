namespace CampusHireHub.BLL.DTOs.Task
{
    public class TaskSearchDto
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
        public decimal? MinBudget { get; set; }
        public decimal? MaxBudget { get; set; }
        public DateTime? DeadlineBefore { get; set; }
        public int? SkillId { get; set; }
        public string? SortBy { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
