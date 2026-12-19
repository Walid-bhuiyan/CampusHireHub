using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface IOtpCodeRepository
    {
        Task<OtpCode?> GetLatestActiveAsync(int userId, string purpose);
        Task<OtpCode?> GetLatestAsync(int userId, string purpose);
        Task AddAsync(OtpCode otp);
        Task UpdateAsync(OtpCode otp);
        Task ExpireActiveCodesAsync(int userId, string purpose);
    }
}
