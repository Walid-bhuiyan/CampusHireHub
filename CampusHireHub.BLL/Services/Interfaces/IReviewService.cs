using CampusHireHub.BLL.DTOs;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface IReviewService
{
    Task<List<ReviewDto>> GetPublicByTaskAsync(int taskId);
    Task<ReviewDto> CreateAsync(int assignmentId, string direction, ReviewInputDto dto);
    Task<ReviewDto> UpdateAsync(int id, ReviewInputDto dto);
}