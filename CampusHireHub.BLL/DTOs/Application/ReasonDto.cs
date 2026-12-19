using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs.Application
{
    // used for withdraw, reject, abandon and cancel
    public class ReasonDto
    {
        [MaxLength(500, ErrorMessage = "Reason can not be more than 500 characters")]
        public string? Reason { get; set; }
    }
}
