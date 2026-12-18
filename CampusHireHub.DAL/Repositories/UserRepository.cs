
using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUsersAsync();

        Task<User?> GetByIdAsync(int id);

        Task<bool> BlockUserAsync(int id, string reason);

        Task<bool> UnblockUserAsync(int id);

        Task<bool> IsAdminAsync(int id);
        Task<int> RevokeRefreshTokensAsync(int userId);
    }

    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => !u.IsDeleted)
                .OrderByDescending(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        }

        public async Task<bool> IsAdminAsync(int id)
        {
            return await _context.Users
                .AnyAsync(u =>
                    u.Id == id &&
                    u.Role == "Admin" &&
                    !u.IsDeleted);
        }

        public async Task<bool> BlockUserAsync(int id, string reason)
        {
            var user = await GetByIdAsync(id);

            if (user == null || user.IsBlocked)
                return false;

            var now = DateTime.UtcNow;

            user.IsBlocked = true;
            user.BlockReason = reason;
            user.BlockedAt = now;
            user.UpdatedAt = now;

            var activeTokens = await _context.RefreshTokens
                .Where(t => t.UserId == id && t.RevokedAt == null)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAt = now;
            }

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<bool> UnblockUserAsync(int id)
        {
            var user = await GetByIdAsync(id);

            if (user == null || !user.IsBlocked)
                return false;

            user.IsBlocked = false;
            user.BlockReason = null;
            user.BlockedAt = null;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        public async Task<int> RevokeRefreshTokensAsync(int userId)
        {
            var now = DateTime.UtcNow;

            var activeTokens = await _context.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ToListAsync();

            foreach (var token in activeTokens)
            {
                token.RevokedAt = now;
            }

            await _context.SaveChangesAsync();

            return activeTokens.Count;
        }
    }
}
