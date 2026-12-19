using CampusHireHub.DAL.EF;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.DAL.Repositories.Implementations
{
    public class OtpCodeRepository : IOtpCodeRepository
    {
        private readonly AppDbContext _db;

        public OtpCodeRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<OtpCode?> GetLatestActiveAsync(int userId, string purpose)
        {
            var now = DateTime.UtcNow;
            return await _db.OtpCodes
                .Where(o => o.UserId == userId && o.Purpose == purpose && o.UsedAt == null && o.ExpiresAt > now)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<OtpCode?> GetLatestAsync(int userId, string purpose)
        {
            return await _db.OtpCodes
                .Where(o => o.UserId == userId && o.Purpose == purpose)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task AddAsync(OtpCode otp)
        {
            await _db.OtpCodes.AddAsync(otp);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(OtpCode otp)
        {
            _db.Entry(otp).State = EntityState.Modified;
            await _db.SaveChangesAsync();
        }

        // when a new code is sent the old ones should stop working
        public async Task ExpireActiveCodesAsync(int userId, string purpose)
        {
            var now = DateTime.UtcNow;
            await _db.OtpCodes
                .Where(o => o.UserId == userId && o.Purpose == purpose && o.UsedAt == null && o.ExpiresAt > now)
                .ExecuteUpdateAsync(s => s.SetProperty(o => o.ExpiresAt, now));
        }
    }
}
