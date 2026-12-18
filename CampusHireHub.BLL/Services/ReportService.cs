
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories;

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

        public ReportService(
            IReportRepository repository,
            IUserRepository userRepository,
            IAdminActionLogService actionLogService)
        {
            _repository = repository;
            _userRepository = userRepository;
            _actionLogService = actionLogService;
        }

        private static ReportResponseDto MapToDto(Report report)
        {
            return new ReportResponseDto
            {
                Id = report.Id,
                Reason = report.Reason,
                Description = report.Description,
                Status = report.Status,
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

            if (dto.TaskItemId.HasValue)
                targetCount++;

            if (dto.ReviewId.HasValue)
                targetCount++;

            if (targetCount != 1)
                throw new ArgumentException(
                    "A report must target exactly one user, task, or review.");

            if (dto.ReportedUserId.HasValue && dto.ReportedUserId.Value <= 0)
                throw new ArgumentException("Invalid reported user ID.");

            if (dto.TaskItemId.HasValue && dto.TaskItemId.Value <= 0)
                throw new ArgumentException("Invalid task ID.");

            if (dto.ReviewId.HasValue && dto.ReviewId.Value <= 0)
                throw new ArgumentException("Invalid review ID.");

            if (string.IsNullOrWhiteSpace(dto.Reason))
                throw new ArgumentException("Report reason is required.");

            if (dto.Reason.Trim().Length > 100)
                throw new ArgumentException("Report reason cannot exceed 100 characters.");

            if (string.IsNullOrWhiteSpace(dto.Description))
                throw new ArgumentException("Report description is required.");

            if (dto.Description.Trim().Length < 10 ||
                dto.Description.Trim().Length > 1000)
                throw new ArgumentException(
                    "Report description must be between 10 and 1000 characters.");

            // Prevent users from reporting themselves.
            if (dto.ReportedUserId == reporterId)
                throw new ArgumentException("You cannot report yourself.");

            // Validate reported user existence.
            if (dto.ReportedUserId.HasValue)
            {
                var reportedUser = await _userRepository
                    .GetByIdAsync(dto.ReportedUserId.Value);

                if (reportedUser == null)
                    throw new ArgumentException("Reported user not found.");
            }

            // Prevent duplicate pending reports for the same target.
            bool alreadyReported = await _repository.HasPendingReportAsync(
                dto.ReportedUserId,
                dto.TaskItemId,
                dto.ReviewId);

            if (alreadyReported)
                throw new InvalidOperationException(
                    "A pending report already exists for this target.");

            var report = new Report
            {
                ReporterId = reporterId,
                ReportedUserId = dto.ReportedUserId,
                TaskItemId = dto.TaskItemId,
                ReviewId = dto.ReviewId,
                Reason = dto.Reason.Trim(),
                Description = dto.Description.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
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

            if (dto.AdminNote?.Trim().Length > 500)
                throw new ArgumentException(
                    "Admin note cannot exceed 500 characters.");

            var report = await _repository.GetByIdAsync(id);

            if (report == null || report.Status == "Resolved")
                return false;

            report.Status = "Resolved";
            report.AdminNote = string.IsNullOrWhiteSpace(dto.AdminNote)
                ? null
                : dto.AdminNote.Trim();

            report.ResolvedById = adminId;
            report.ResolvedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(report);

            await _actionLogService.CreateLogAsync(
                adminId,
                "Resolve Report",
                "Report",
                id,
                report.AdminNote);

            return true;
        }
    }
}
