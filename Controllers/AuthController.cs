using CampusHireHub.BLL.DTOs;
using CampusHireHub.BLL.DTOs.Auth;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.Guard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CampusHireHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            var user = await _authService.RegisterAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new
            {
                message = "Registration successful. An OTP has been sent to your email",
                user
            });
        }

        [HttpPost("verify-email")]
        public async Task<IActionResult> VerifyEmail([FromBody] VerifyOtpDto dto)
        {
            await _authService.VerifyEmailAsync(dto);
            return Ok(new MessageDto("Email verified successfully. You can login now"));
        }

        [HttpPost("resend-verification")]
        public async Task<IActionResult> ResendVerification([FromBody] EmailDto dto)
        {
            await _authService.ResendVerificationAsync(dto.Email);
            return Ok(new MessageDto("If the account exists and is not verified, a new OTP has been sent"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto, GetIpAddress());
            return Ok(result);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
        {
            var result = await _authService.RefreshAsync(dto.RefreshToken, GetIpAddress());
            return Ok(result);
        }

        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenDto dto)
        {
            await _authService.LogoutAsync(User.GetUserId(), dto.RefreshToken);
            return NoContent();
        }

        [Authorize]
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            await _authService.LogoutAllAsync(User.GetUserId());
            return NoContent();
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] EmailDto dto)
        {
            await _authService.ForgotPasswordAsync(dto.Email);
            return Ok(new MessageDto("If an account exists with this email, a reset OTP has been sent"));
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            await _authService.ResetPasswordAsync(dto);
            return Ok(new MessageDto("Password has been reset. Please login with the new password"));
        }

        [Authorize]
        [HttpPost("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            await _authService.ChangePasswordAsync(User.GetUserId(), dto);
            return Ok(new MessageDto("Password changed successfully. Please login again on your other devices"));
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var user = await _authService.GetCurrentUserAsync(User.GetUserId());
            return Ok(user);
        }

        private string? GetIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }
    }
}
