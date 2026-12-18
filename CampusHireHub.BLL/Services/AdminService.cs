
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CampusHireHub.BLL.DTOs;
using CampusHireHub.DAL.Repositories;
using CampusHireHub.DAL.Repositories.Interfaces;

using CampusHireHub.BLL.Services;

namespace CampusHireHub.BLL.Services
{
    public interface IAdminService
    {
        Task<AdminDashboardDto> GetDashboardAsync();

        Task<List<AdminUserResponseDto>> GetAllUsersAsync();

        Task<AdminUserDetailsDto?> GetUserByIdAsync(int id);

        Task<bool> BlockUserAsync(int id, int adminId, string reason);

        Task<bool> UnblockUserAsync(int id, int adminId);
    }

    public class AdminService : IAdminService
    {
        private readonly IUserRepository _userRepository;
        private readonly IAdminRepository _adminRepository;
        private readonly IAdminActionLogService _actionLogService;

        public AdminService(
            IUserRepository userRepository,
            IAdminRepository adminRepository,
            IAdminActionLogService actionLogService)
        {
            _userRepository = userRepository;
            _adminRepository = adminRepository;
            _actionLogService = actionLogService;
        }

        public async Task<AdminDashboardDto> GetDashboardAsync()
        {
            var totalUsers = await _adminRepository.GetTotalUsersAsync();
            var newUsers = await _adminRepository.GetNewUsersAsync();
            var blockedUsers = await _adminRepository.GetBlockedUsersAsync();
            var pendingReports = await _adminRepository.GetPendingReportsAsync();
            var totalReports = await _adminRepository.GetTotalReportsAsync();

            return new AdminDashboardDto
            {
                TotalUsers = totalUsers,
                NewUsers = newUsers,
                BlockedUsers = blockedUsers,
                PendingReports = pendingReports,
                TotalReports = totalReports
            };
        }

        public async Task<List<AdminUserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();

            return users.Select(user => new AdminUserResponseDto
            {
                Id = user.Id,
                Email = user.Email,
                IsBlocked = user.IsBlocked
            }).ToList();
        }

        public async Task<AdminUserDetailsDto?> GetUserByIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Invalid user ID.");

            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return null;

            return new AdminUserDetailsDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role,
                IsEmailVerified = user.IsEmailVerified,
                IsBlocked = user.IsBlocked,
                BlockReason = user.BlockReason,
                CreatedAt = user.CreatedAt,
                BlockedAt = user.BlockedAt,
                UpdatedAt = user.UpdatedAt
            };
        }

        public async Task<bool> BlockUserAsync(int id, int adminId, string reason)
        {
            if (id <= 0 || adminId <= 0)
                throw new ArgumentException("Invalid user or admin ID.");

            if (id == adminId)
                throw new InvalidOperationException("Admin cannot block themselves.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("Block reason is required.");

            if (reason.Trim().Length > 500)
                throw new ArgumentException("Reason cannot exceed 500 characters.");

            if (!await _userRepository.IsAdminAsync(adminId))
                throw new UnauthorizedAccessException("Only admins can perform this action.");

            if (await _userRepository.IsAdminAsync(id))
                throw new InvalidOperationException("An admin cannot block another admin.");

            var success = await _userRepository.BlockUserAsync(id, reason.Trim());

            if (!success)
                return false;

            await _actionLogService.CreateLogAsync(
                adminId,
                "Block User",
                "User",
                id,
                reason.Trim());

            return true;
        }

        public async Task<bool> UnblockUserAsync(int id, int adminId)
        {
            if (id <= 0 || adminId <= 0)
                throw new ArgumentException("Invalid user or admin ID.");

            if (!await _userRepository.IsAdminAsync(adminId))
                throw new UnauthorizedAccessException("Only admins can perform this action.");

            if (await _userRepository.IsAdminAsync(id))
                throw new InvalidOperationException(
                    "Admin accounts cannot be unblocked through this operation.");

            var success = await _userRepository.UnblockUserAsync(id);

            if (!success)
                return false;

            await _actionLogService.CreateLogAsync(
                adminId,
                "Unblock User",
                "User",
                id,
                "User unblocked by admin");

            return true;
        }
    }
}
