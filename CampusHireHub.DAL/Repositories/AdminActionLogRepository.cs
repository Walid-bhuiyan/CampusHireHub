
using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories
{
    public interface IAdminActionLogRepository
    {
        Task<List<AdminActionLog>> GetAllAsync();

        Task AddAsync(AdminActionLog log);
    }

    public class AdminActionLogRepository : IAdminActionLogRepository
    {
        private readonly AppDbContext _context;

        public AdminActionLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminActionLog>> GetAllAsync()
        {
            return await _context.AdminActionLogs
                .AsNoTracking()
                .OrderByDescending(log => log.CreatedAt)
                .ToListAsync();
        }

        public async Task AddAsync(AdminActionLog log)
        {
            await _context.AdminActionLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}
