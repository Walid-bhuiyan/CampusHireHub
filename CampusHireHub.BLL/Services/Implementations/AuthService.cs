using System.Security.Cryptography;
using AutoMapper;
using CampusHireHub.BLL.DTOs.Auth;
using CampusHireHub.BLL.Exceptions;
using CampusHireHub.BLL.Services.Interfaces;
using CampusHireHub.DAL.Model;
using CampusHireHub.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CampusHireHub.BLL.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private const int MaxFailedLogins = 5;
        private const int LockoutMinutes = 15;
        private const int OtpValidMinutes = 10;
        private const int OtpMaxAttempts = 5;
        private const int OtpResendSeconds = 60;

        private const string EmailVerify = "EmailVerify";
        private const string PasswordReset = "PasswordReset";

        private readonly IUserRepository _userRepo;
        private readonly IRefreshTokenRepository _refreshTokenRepo;
        private readonly IOtpCodeRepository _otpRepo;
        private readonly ITokenService _tokenService;
        private readonly IEmailService _emailService;
        private readonly IMapper _mapper;

        public AuthService(IUserRepository userRepo, IRefreshTokenRepository refreshTokenRepo, IOtpCodeRepository otpRepo,
            ITokenService tokenService, IEmailService emailService, IMapper mapper)
        {
            _userRepo = userRepo;
            _refreshTokenRepo = refreshTokenRepo;
            _otpRepo = otpRepo;
            _tokenService = tokenService;
            _emailService = emailService;
            _mapper = mapper;
        }

        public async Task<UserDto> RegisterAsync(RegisterDto dto)
        {
            string email = NormalizeEmail(dto.Email);

            var existing = await _userRepo.GetByEmailAsync(email);
            if (existing != null)
            {
                if (!existing.IsDeleted && !existing.IsEmailVerified)
                {
                    throw AppException.Conflict("This email is already registered but not verified. Please verify it or request a new OTP");
                }
                throw AppException.Conflict("An account with this email already exists");
            }

            var now = DateTime.UtcNow;
            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = "User",
                IsEmailVerified = false,
                TermsAcceptedAt = now,
                CreatedAt = now,
                UpdatedAt = now
            };

            try
            {
                await _userRepo.AddAsync(user);
            }
            catch (DbUpdateException)
            {
                // two requests with the same email at the same time, unique index stops the second one
                throw AppException.Conflict("An account with this email already exists");
            }

            await SendOtpAsync(user, EmailVerify);

            return _mapper.Map<UserDto>(user);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string? ipAddress)
        {
            string email = NormalizeEmail(dto.Email);
            var user = await _userRepo.GetByEmailAsync(email);

            // same message for wrong email and wrong password so nobody can guess emails
            if (user == null || user.IsDeleted)
            {
                throw AppException.Unauthorized("Invalid email or password");
            }

            var now = DateTime.UtcNow;

            if (user.LockoutEnd != null && user.LockoutEnd > now)
            {
                int minutesLeft = (int)Math.Ceiling((user.LockoutEnd.Value - now).TotalMinutes);
                throw AppException.Forbidden($"Account is locked for too many failed attempts. Try again after {minutesLeft} minute(s)");
            }

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                user.FailedLoginCount++;
                if (user.FailedLoginCount >= MaxFailedLogins)
                {
                    user.LockoutEnd = now.AddMinutes(LockoutMinutes);
                    user.FailedLoginCount = 0;
                }
                user.UpdatedAt = now;
                await _userRepo.UpdateAsync(user);

                throw AppException.Unauthorized("Invalid email or password");
            }

            if (user.IsBlocked)
            {
                string reason = string.IsNullOrWhiteSpace(user.BlockReason) ? "" : $" Reason: {user.BlockReason}";
                throw AppException.Forbidden("Your account has been blocked by admin." + reason);
            }

            if (!user.IsEmailVerified)
            {
                throw AppException.Forbidden("Please verify your email before logging in");
            }

            user.FailedLoginCount = 0;
            user.LockoutEnd = null;
            user.LastLoginAt = now;
            user.UpdatedAt = now;
            await _userRepo.UpdateAsync(user);

            var refreshToken = BuildRefreshToken(user, ipAddress, out string plainRefreshToken);
            await _refreshTokenRepo.AddAsync(refreshToken);

            return BuildAuthResponse(user, refreshToken, plainRefreshToken);
        }

        public async Task<AuthResponseDto> RefreshAsync(string refreshToken, string? ipAddress)
        {
            var oldToken = await _refreshTokenRepo.GetByHashAsync(_tokenService.HashToken(refreshToken.Trim()));
            if (oldToken == null)
            {
                throw AppException.Unauthorized("Invalid refresh token");
            }

            if (oldToken.RevokedAt != null)
            {
                // a rotated token is being used again, maybe it was stolen
                // so we log the user out from every device
                if (oldToken.ReplacedByTokenId != null)
                {
                    await _refreshTokenRepo.RevokeAllForUserAsync(oldToken.UserId);
                    throw AppException.Unauthorized("Refresh token was already used. Please login again");
                }
                throw AppException.Unauthorized("Refresh token has been revoked");
            }

            if (oldToken.ExpiresAt <= DateTime.UtcNow)
            {
                throw AppException.Unauthorized("Refresh token has expired. Please login again");
            }

            var user = oldToken.User;
            if (user.IsDeleted)
            {
                throw AppException.Unauthorized("Account not found");
            }
            if (user.IsBlocked)
            {
                await _refreshTokenRepo.RevokeAllForUserAsync(user.Id);
                throw AppException.Forbidden("Your account has been blocked by admin");
            }

            var newToken = BuildRefreshToken(user, ipAddress, out string plainRefreshToken);
            await _refreshTokenRepo.RotateAsync(oldToken, newToken);

            return BuildAuthResponse(user, newToken, plainRefreshToken);
        }

        public async Task LogoutAsync(int userId, string refreshToken)
        {
            var token = await _refreshTokenRepo.GetByHashAsync(_tokenService.HashToken(refreshToken.Trim()));

            // nothing to do if the token is unknown or belongs to someone else
            if (token == null || token.UserId != userId || token.RevokedAt != null)
            {
                return;
            }

            token.RevokedAt = DateTime.UtcNow;
            await _refreshTokenRepo.UpdateAsync(token);
        }

        public async Task LogoutAllAsync(int userId)
        {
            await _refreshTokenRepo.RevokeAllForUserAsync(userId);
        }

        public async Task VerifyEmailAsync(VerifyOtpDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(NormalizeEmail(dto.Email));
            if (user == null || user.IsDeleted)
            {
                throw AppException.BadRequest("OTP is invalid or expired");
            }
            if (user.IsEmailVerified)
            {
                throw AppException.BadRequest("Email is already verified");
            }

            await CheckOtpAsync(user, EmailVerify, dto.Code);

            user.IsEmailVerified = true;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);
        }

        public async Task ResendVerificationAsync(string email)
        {
            var user = await _userRepo.GetByEmailAsync(NormalizeEmail(email));

            // do not tell the client whether the email exists or not
            if (user == null || user.IsDeleted || user.IsEmailVerified)
            {
                return;
            }

            await CheckResendCooldownAsync(user.Id, EmailVerify);
            await SendOtpAsync(user, EmailVerify);
        }

        public async Task ForgotPasswordAsync(string email)
        {
            var user = await _userRepo.GetByEmailAsync(NormalizeEmail(email));
            if (user == null || user.IsDeleted || user.IsBlocked)
            {
                return;
            }

            await CheckResendCooldownAsync(user.Id, PasswordReset);
            await SendOtpAsync(user, PasswordReset);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            var user = await _userRepo.GetByEmailAsync(NormalizeEmail(dto.Email));
            if (user == null || user.IsDeleted)
            {
                throw AppException.BadRequest("OTP is invalid or expired");
            }

            await CheckOtpAsync(user, PasswordReset, dto.Code);

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.FailedLoginCount = 0;
            user.LockoutEnd = null;
            // the otp came to this inbox, so the email is proved
            user.IsEmailVerified = true;
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            // old sessions should not work after a password reset
            await _refreshTokenRepo.RevokeAllForUserAsync(user.Id);
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            var user = await GetActiveUserAsync(userId);

            if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            {
                throw AppException.BadRequest("Current password is incorrect");
            }
            if (dto.CurrentPassword == dto.NewPassword)
            {
                throw AppException.BadRequest("New password must be different from the current password");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _userRepo.UpdateAsync(user);

            await _refreshTokenRepo.RevokeAllForUserAsync(user.Id);
        }

        public async Task<UserDto> GetCurrentUserAsync(int userId)
        {
            var user = await GetActiveUserAsync(userId);
            return _mapper.Map<UserDto>(user);
        }

        // ---------------- helpers ----------------

        private static string NormalizeEmail(string email)
        {
            return email.Trim().ToLower();
        }

        private async Task<User> GetActiveUserAsync(int userId)
        {
            var user = await _userRepo.GetByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                throw AppException.NotFound("User not found");
            }
            return user;
        }

        private RefreshToken BuildRefreshToken(User user, string? ipAddress, out string plainToken)
        {
            plainToken = _tokenService.CreateRefreshToken();

            if (ipAddress != null && ipAddress.Length > 45)
            {
                ipAddress = ipAddress.Substring(0, 45);
            }

            return new RefreshToken
            {
                UserId = user.Id,
                TokenHash = _tokenService.HashToken(plainToken),
                ExpiresAt = DateTime.UtcNow.AddDays(_tokenService.RefreshTokenDays),
                CreatedByIp = ipAddress,
                CreatedAt = DateTime.UtcNow
            };
        }

        private AuthResponseDto BuildAuthResponse(User user, RefreshToken refreshToken, string plainRefreshToken)
        {
            string accessToken = _tokenService.CreateAccessToken(user, out DateTime accessExpires);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                AccessTokenExpiresAt = accessExpires,
                RefreshToken = plainRefreshToken,
                RefreshTokenExpiresAt = refreshToken.ExpiresAt,
                User = _mapper.Map<UserDto>(user)
            };
        }

        private async Task CheckResendCooldownAsync(int userId, string purpose)
        {
            var last = await _otpRepo.GetLatestAsync(userId, purpose);
            if (last != null && last.CreatedAt > DateTime.UtcNow.AddSeconds(-OtpResendSeconds))
            {
                throw AppException.TooManyRequests($"Please wait {OtpResendSeconds} seconds before requesting another OTP");
            }
        }

        private async Task SendOtpAsync(User user, string purpose)
        {
            // old codes of the same purpose stop working
            await _otpRepo.ExpireActiveCodesAsync(user.Id, purpose);

            string code = RandomNumberGenerator.GetInt32(0, 1000000).ToString("D6");

            var otp = new OtpCode
            {
                UserId = user.Id,
                Purpose = purpose,
                CodeHash = BCrypt.Net.BCrypt.HashPassword(code),
                ExpiresAt = DateTime.UtcNow.AddMinutes(OtpValidMinutes),
                AttemptCount = 0,
                CreatedAt = DateTime.UtcNow
            };
            await _otpRepo.AddAsync(otp);

            string subject = purpose == EmailVerify ? "Verify your CampusHireHub account" : "Reset your CampusHireHub password";
            string body = $"Hi {user.FullName},\n\nYour OTP code is {code}. It will expire in {OtpValidMinutes} minutes.\n" +
                          "If you did not request this, please ignore this email.\n\nCampusHireHub";

            await _emailService.SendAsync(user.Email, subject, body);
        }

        private async Task CheckOtpAsync(User user, string purpose, string code)
        {
            var otp = await _otpRepo.GetLatestActiveAsync(user.Id, purpose);
            if (otp == null)
            {
                throw AppException.BadRequest("OTP is invalid or expired. Please request a new one");
            }

            if (otp.AttemptCount >= OtpMaxAttempts)
            {
                throw AppException.BadRequest("Too many wrong attempts. Please request a new OTP");
            }

            if (!BCrypt.Net.BCrypt.Verify(code.Trim(), otp.CodeHash))
            {
                otp.AttemptCount++;
                await _otpRepo.UpdateAsync(otp);

                int left = OtpMaxAttempts - otp.AttemptCount;
                if (left <= 0)
                {
                    throw AppException.BadRequest("Too many wrong attempts. Please request a new OTP");
                }
                throw AppException.BadRequest($"Wrong OTP. {left} attempt(s) left");
            }

            otp.UsedAt = DateTime.UtcNow;
            await _otpRepo.UpdateAsync(otp);
        }
    }
}
