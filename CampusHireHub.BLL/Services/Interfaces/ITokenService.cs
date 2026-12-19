using CampusHireHub.DAL.Model;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface ITokenService
    {
        string CreateAccessToken(User user, out DateTime expiresAt);
        string CreateRefreshToken();
        string HashToken(string token);
        int RefreshTokenDays { get; }
    }
}
