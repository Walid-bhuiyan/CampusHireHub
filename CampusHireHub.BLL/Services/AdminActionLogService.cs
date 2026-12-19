
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories;

namespace CampusHireHub.BLL.Services
{
    public interface IAdminActionLogService
    {
        Task<List<AdminActionLogResponseDto>> GetAllLogsAsync();

        Task CreateLogAsync(
            int adminId,
            string action,
            string targetType,
            int targetId,
            string? reason);
    }

    public class AdminActionLogService : IAdminActionLogService
    {
        private readonly IAdminActionLogRepository _repository;

        public AdminActionLogService(IAdminActionLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<AdminActionLogResponseDto>> GetAllLogsAsync()
        {
            var logs = await _repository.GetAllAsync();

            return logs.Select(log => new AdminActionLogResponseDto
            {
                Id = log.Id,
                AdminId = log.AdminId,
                Action = log.Action,
                TargetType = log.TargetType,
                TargetId = log.TargetId,
                Reason = log.Reason,
                CreatedAt = log.CreatedAt
            }).ToList();
        }

        public async Task CreateLogAsync(
            int adminId,
            string action,
            string targetType,
            int targetId,
            string? reason)
        {
            if (adminId <= 0)
                throw new ArgumentException("Invalid Admin ID.");

            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("Action is required.");

            if (action.Trim().Length > 50)
                throw new ArgumentException("Action cannot exceed 50 characters.");

            if (string.IsNullOrWhiteSpace(targetType))
                throw new ArgumentException("Target type is required.");

            if (targetType.Trim().Length > 20)
                throw new ArgumentException("Target type cannot exceed 20 characters.");

            if (targetId <= 0)
                throw new ArgumentException("Invalid Target ID.");

            if (reason?.Length > 1000)
                throw new ArgumentException("Reason cannot exceed 1000 characters.");

            var log = new AdminActionLog
            {
                AdminId = adminId,
                Action = action.Trim(),
                TargetType = targetType.Trim(),
                TargetId = targetId,
                Reason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(log);
        }
    }
}
