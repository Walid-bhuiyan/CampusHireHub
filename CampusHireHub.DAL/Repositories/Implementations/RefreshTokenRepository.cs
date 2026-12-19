using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _db;

        public RefreshTokenRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<RefreshToken?> GetByHashAsync(string tokenHash)
        {
            return await _db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        }

        public async Task AddAsync(RefreshToken token)
        {
            await _db.RefreshTokens.AddAsync(token);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(RefreshToken token)
        {
            _db.Entry(token).State = EntityState.Modified;
            await _db.SaveChangesAsync();
        }

        // new token must be saved first so that we get its Id for ReplacedByTokenId
        public async Task RotateAsync(RefreshToken oldToken, RefreshToken newToken)
        {
            using var transaction = await _db.Database.BeginTransactionAsync();

            await _db.RefreshTokens.AddAsync(newToken);
            await _db.SaveChangesAsync();

            oldToken.RevokedAt = DateTime.UtcNow;
            oldToken.ReplacedByTokenId = newToken.Id;
            await _db.SaveChangesAsync();

            await transaction.CommitAsync();
        }

        public async Task RevokeAllForUserAsync(int userId)
        {
            var now = DateTime.UtcNow;
            await _db.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.RevokedAt, now));
        }
    }
}
