using CampusHireHub.BLL.DTOs.Auth;

namespace CampusHireHub.BLL.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserDto> RegisterAsync(RegisterDto dto);
        Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress);
        Task<AuthResponseDto> RefreshAsync(string refreshToken, string? ipAddress);
        Task LogoutAsync(int userId, string refreshToken);
        Task LogoutAllAsync(int userId);
        Task VerifyEmailAsync(VerifyOtpDto dto);
        Task ResendVerificationAsync(string email);
        Task ForgotPasswordAsync(string email);
        Task ResetPasswordAsync(ResetPasswordDto dto);
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto);
        Task<UserDto> GetCurrentUserAsync(int userId);
    }
}
