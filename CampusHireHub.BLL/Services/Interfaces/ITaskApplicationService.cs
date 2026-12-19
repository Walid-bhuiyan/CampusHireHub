using CampusHireHub.BLL.DTOs.Application;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface ITaskApplicationService
    {
        Task<ApplicationDto> ApplyAsync(int userId, CreateApplicationDto dto);
        Task<List<ApplicationDto>> GetMyApplicationsAsync(int userId);
        Task<List<ApplicationDto>> GetTaskApplicationsAsync(int userId, int taskId);
        Task<ApplicationDto> GetByIdAsync(int userId, int applicationId);
        Task<ApplicationDto> UpdateAsync(int userId, int applicationId, UpdateApplicationDto dto);
        Task<ApplicationDto> WithdrawAsync(int userId, int applicationId, string? reason);
        Task<ApplicationDto> RejectAsync(int userId, int applicationId, string reason);
        Task<AssignmentDto> AcceptAsync(int userId, int applicationId);
    }
}
