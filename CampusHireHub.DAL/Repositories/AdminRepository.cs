
using System;
using System.Threading.Tasks;
using CampusHireHub.DAL.EF;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories
{
    public interface IAdminRepository
    {
        Task<int> GetTotalUsersAsync();
        Task<int> GetNewUsersAsync();
        Task<int> GetBlockedUsersAsync();
        Task<int> GetPendingReportsAsync();
        Task<int> GetTotalReportsAsync();
    }

    public class AdminRepository : IAdminRepository
    {
        private readonly AppDbContext _context;

        public AdminRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalUsersAsync()
        {
            return await _context.Users
                .CountAsync(u => !u.IsDeleted);
        }

        public async Task<int> GetNewUsersAsync()
        {
            var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

            return await _context.Users
                .CountAsync(u =>
                    !u.IsDeleted &&
                    u.CreatedAt >= thirtyDaysAgo);
        }

        public async Task<int> GetBlockedUsersAsync()
        {
            return await _context.Users
                .CountAsync(u =>
                    !u.IsDeleted &&
                    u.IsBlocked);
        }

        public async Task<int> GetPendingReportsAsync()
        {
            return await _context.Reports
                .CountAsync(r => r.Status == "Pending");
        }

        public async Task<int> GetTotalReportsAsync()
        {
            return await _context.Reports.CountAsync();
        }
    }
}
