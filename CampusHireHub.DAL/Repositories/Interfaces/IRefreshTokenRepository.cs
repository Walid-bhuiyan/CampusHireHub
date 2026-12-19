using CampusHireHub.DAL.Model;

namespace CampusHireHub.DAL.Repositories.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByHashAsync(string tokenHash);
        Task AddAsync(RefreshToken token);
        Task UpdateAsync(RefreshToken token);
        Task RotateAsync(RefreshToken oldToken, RefreshToken newToken);
        Task RevokeAllForUserAsync(int userId);
    }
}
