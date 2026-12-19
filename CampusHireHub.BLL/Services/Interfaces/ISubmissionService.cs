using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.DTOs.Task;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface ISubmissionService
{
    Task<SubmissionDto> CreateAsync(int userId, int taskId, string note, List<UploadFileDto> files, List<string> links);
    Task<List<SubmissionDto>> GetHistoryAsync(int userId, bool isAdmin, int taskId);
    Task<AttachmentStreamDto> GetFileAsync(int userId, bool isAdmin, int submissionId, int fileId);
    Task<SubmissionDto> RequestRevisionAsync(int userId, int id, string reason);
    Task<SubmissionDto> ApproveAsync(int userId, int id);
    Task AutoApproveDueAsync();
}
