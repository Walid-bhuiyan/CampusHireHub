using CampusHireHub.BLL.DTOs.Task;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface ITaskService
    {
        Task<TaskDto> CreateAsync(int userId, CreateTaskDto dto);
        Task<PagedResult<TaskDto>> GetAsync(int userId, TaskSearchDto search);
        Task<TaskDto> GetByIdAsync(int userId, int taskId);
        Task<TaskDto> UpdateAsync(int userId, int taskId, UpdateTaskDto dto);
        Task DeleteAsync(int userId, int taskId);
        Task<TaskDto> CancelAsync(int userId, int taskId, CancelTaskDto dto);
        Task<TaskDto> RepostAsync(int userId, int taskId, RepostTaskDto dto);
        Task<AttachmentDto> AddAttachmentAsync(int userId, int taskId, string fileName, Stream stream, string contentType, long size);
        Task DeleteAttachmentAsync(int userId, int taskId, int attachmentId);
        Task<AttachmentStreamDto> GetAttachmentAsync(int taskId, int attachmentId);
        Task<List<TaskDto>> GetMyPostedAsync(int userId);
        Task<List<TaskDto>> GetMyWorkAsync(int userId);
    }
}
