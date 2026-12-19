
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories;
using CampusHireHub.DAL.Repositories.Interfaces;

namespace CampusHireHub.BLL.Services
{
    public interface IReportService
    {
        Task<List<ReportResponseDto>> GetAllReportsAsync();
        Task<List<ReportResponseDto>> GetMyReportsAsync(int reporterId);
        Task<ReportResponseDto?> GetReportByIdAsync(int id);
        Task CreateReportAsync(int reporterId, CreateReportDto dto);
        Task<bool> ResolveReportAsync(int id, int adminId, ResolveReportDto dto);
    }

    public class ReportService : IReportService
    {
        private readonly IReportRepository _repository;
        private readonly IUserRepository _userRepository;
        private readonly IAdminActionLogService _actionLogService;
        private readonly INotificationService _notificationService;

        public ReportService(
            IReportRepository repository,
            IUserRepository userRepository,
            IAdminActionLogService actionLogService,
            INotificationService notificationService)
        {
            _repository = repository;
            _userRepository = userRepository;
            _actionLogService = actionLogService;
            _notificationService = notificationService;
        }

        private static ReportResponseDto MapToDto(Report report)
        {
            return new ReportResponseDto
            {
                Id = report.Id,
                Reason = report.Reason,
                Details = report.Details,
                Status = report.Status,
                AdminAction = report.AdminAction,
                AdminNote = report.AdminNote,
                CreatedAt = report.CreatedAt,
                ResolvedAt = report.ResolvedAt
            };
        }

        public async Task<List<ReportResponseDto>> GetAllReportsAsync()
        {
            var reports = await _repository.GetAllAsync();
            return reports.Select(MapToDto).ToList();
        }

        public async Task<List<ReportResponseDto>> GetMyReportsAsync(int reporterId)
        {
            if (reporterId <= 0)
                throw new ArgumentException("Invalid reporter ID.");

            var reports = await _repository.GetByReporterAsync(reporterId);
            return reports.Select(MapToDto).ToList();
        }

        public async Task<ReportResponseDto?> GetReportByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid report ID.");

            var report = await _repository.GetByIdAsync(id);

            return report == null ? null : MapToDto(report);
        }

        public async Task CreateReportAsync(int reporterId, CreateReportDto dto)
        {
            if (reporterId <= 0)
                throw new ArgumentException("Invalid reporter ID.");

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            int targetCount = 0;

            if (dto.ReportedUserId.HasValue)
                targetCount++;

            if (dto.ReportedTaskId.HasValue)
                targetCount++;

            if (dto.ReportedReviewId.HasValue)
                targetCount++;

            if (targetCount != 1)
                throw new ArgumentException(
                    "A report must target exactly one user, task, or review.");

            if (dto.ReportedUserId.HasValue && dto.ReportedUserId.Value <= 0)
                throw new ArgumentException("Invalid reported user ID.");

            if (dto.ReportedTaskId.HasValue && dto.ReportedTaskId.Value <= 0)
                throw new ArgumentException("Invalid task ID.");

            if (dto.ReportedReviewId.HasValue && dto.ReportedReviewId.Value <= 0)
                throw new ArgumentException("Invalid review ID.");

            if (string.IsNullOrWhiteSpace(dto.Reason) ||
                dto.Reason.Trim().Length > 100)
                throw new ArgumentException("Reason must be between 1 and 100 characters.");

            if (string.IsNullOrWhiteSpace(dto.Details) ||
                dto.Details.Trim().Length < 10 ||
                dto.Details.Trim().Length > 1000)
                throw new ArgumentException(
                    "Report details must be between 10 and 1000 characters.");

            if (dto.ReportedUserId == reporterId)
                throw new ArgumentException("You cannot report yourself.");

            if (dto.ReportedUserId.HasValue)
            {
                var reportedUser = await _userRepository
                    .GetByIdAsync(dto.ReportedUserId.Value);

                if (reportedUser == null)
                    throw new ArgumentException("Reported user not found.");
            }

            bool alreadyReported = await _repository.HasPendingReportAsync(
                dto.ReportedUserId,
                dto.ReportedTaskId,
                dto.ReportedReviewId);

            if (alreadyReported)
                throw new InvalidOperationException(
                    "A pending report already exists for this target.");

            var report = new Report
            {
                ReporterId = reporterId,
                ReportedUserId = dto.ReportedUserId,
                ReportedTaskId = dto.ReportedTaskId,
                ReportedReviewId = dto.ReportedReviewId,
                Reason = dto.Reason.Trim(),
                Details = dto.Details.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(report);
        }

        public async Task<bool> ResolveReportAsync(
            int id,
            int adminId,
            ResolveReportDto dto)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid report ID.");

            if (adminId <= 0)
                throw new ArgumentException("Invalid admin ID.");

            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            var status = dto.Status?.Trim();
            var adminAction = dto.AdminAction?.Trim();

            if (status != "Resolved" && status != "Dismissed")
                throw new ArgumentException(
                    "Status must be either Resolved or Dismissed.");

            if (string.IsNullOrWhiteSpace(adminAction) ||
                adminAction.Length > 100)
                throw new ArgumentException(
                    "Admin action must be between 1 and 100 characters.");

            if (dto.AdminNote?.Trim().Length > 500)
                throw new ArgumentException(
                    "Admin note cannot exceed 500 characters.");

            var report = await _repository.GetByIdAsync(id);

            if (report == null || report.Status != "Pending")
                return false;

            report.Status = status;
            report.AdminAction = adminAction;
            report.AdminNote = string.IsNullOrWhiteSpace(dto.AdminNote)
                ? null
                : dto.AdminNote.Trim();

            report.ResolvedById = adminId;
            report.ResolvedAt = DateTime.UtcNow;
            report.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(report);

            await _actionLogService.CreateLogAsync(
                adminId,
                status == "Resolved" ? "Resolve Report" : "Dismiss Report",
                "Report",
                id,
                adminAction);

            await _notificationService.CreateAsync(
                report.ReporterId,
                "ReportResolved",
                "Report Update",
                $"Your report #{id} has been {status.ToLowerInvariant()}.",
                "Report",
                id);

            return true;
        }
    }
}
