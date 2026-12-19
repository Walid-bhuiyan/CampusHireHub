using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Task
{
    public class RepostTaskDto
    {
        [Required(ErrorMessage = "New deadline is required")]
        public DateTime Deadline { get; set; }

        public decimal? Budget { get; set; }
    }
}
