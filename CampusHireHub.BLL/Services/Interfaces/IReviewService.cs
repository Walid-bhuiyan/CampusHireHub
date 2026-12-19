using CampusHireHub.BLL.DTOs;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface IReviewService
{
    Task<List<ReviewDto>> GetPublicByTaskAsync(int taskId);
    Task<ReviewDto> CreateAsync(int userId, int taskId, ReviewInputDto dto);
    Task<ReviewDto> UpdateAsync(int userId, int id, ReviewInputDto dto);
}