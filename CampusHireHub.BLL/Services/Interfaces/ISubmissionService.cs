using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Services.Interfaces;

public interface ISubmissionService
{
    Task<SubmissionDto> CreateAsync(int assignmentId, string note,
        List<SubmissionFile> files, List<string> links);
    Task<List<SubmissionDto>> GetHistoryAsync(int taskId);
    Task<SubmissionDto> RequestRevisionAsync(int id, string reason);
    Task<SubmissionDto> ApproveAsync(int id, bool automatic = false);
    Task AutoApproveDueAsync();
}