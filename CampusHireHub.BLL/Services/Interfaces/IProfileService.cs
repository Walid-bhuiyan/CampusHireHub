using CampusHireHub.BLL.DTOs;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface IProfileService
{
    Task<ProfileResponseDto> GetAsync(int userId);
    Task<ProfileResponseDto> UpdateAsync(int userId, UpdateProfileDto dto);
    Task<PublicProfileDto> GetPublicAsync(int userId);
    Task<List<ReviewDto>> GetPublicReviewsAsync(int userId);
    Task<ProfileResponseDto> UploadPictureAsync(int userId, UploadFileDto file);
    Task DeletePictureAsync(int userId);
    Task<CampusHireHub.BLL.DTOs.Task.AttachmentStreamDto> GetPictureAsync(int userId);
    Task DeactivateAccountAsync(int userId, string password);
}