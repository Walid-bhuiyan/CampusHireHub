using System.ComponentModel.DataAnnotations;

namespace CampusHireHub.BLL.DTOs;

public class ReviewInputDto
{
    [Range(1, 5)]
    public byte Rating { get; set; }

    [MaxLength(1000)]
    public string? Comment { get; set; }
}