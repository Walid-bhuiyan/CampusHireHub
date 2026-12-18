
using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories
{
    public interface IReportRepository
    {
        Task<List<Report>> GetAllAsync();

        Task<Report?> GetByIdAsync(int id);

        Task<List<Report>> GetByReporterAsync(int reporterId);

        Task<bool> HasPendingReportAsync(
            int? reportedUserId,
            int? taskItemId,
            int? reviewId);

        Task AddAsync(Report report);

        Task UpdateAsync(Report report);
    }

    public class ReportRepository : IReportRepository
    {
        private readonly AppDbContext _context;

        public ReportRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Report>> GetAllAsync()
        {
            return await _context.Reports
                .AsNoTracking()
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<Report?> GetByIdAsync(int id)
        {
            return await _context.Reports
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<Report>> GetByReporterAsync(int reporterId)
        {
            return await _context.Reports
                .AsNoTracking()
                .Where(r => r.ReporterId == reporterId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // Check whether a pending report already exists for the target
        public async Task<bool> HasPendingReportAsync(
            int? reportedUserId,
            int? taskItemId,
            int? reviewId)
        {
            return await _context.Reports.AnyAsync(r =>
                r.Status == "Pending" &&
                (
                    (reportedUserId.HasValue &&
                     r.ReportedUserId == reportedUserId) ||

                    (taskItemId.HasValue &&
                     r.TaskItemId == taskItemId) ||

                    (reviewId.HasValue &&
                     r.ReviewId == reviewId)
                ));
        }

        public async Task AddAsync(Report report)
        {
            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Report report)
        {
            _context.Reports.Update(report);
            await _context.SaveChangesAsync();
        }
    }
}
