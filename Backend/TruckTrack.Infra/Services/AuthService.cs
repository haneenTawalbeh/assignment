using FluentValidation;
using Microsoft.Extensions.Configuration;
using System;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Security;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class AuthService(
        IUnitOfWork unitOfWork,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IEmailService emailService,
        IConfiguration configuration,
        IValidator<LoginDto> loginValidator,
        IValidator<ChangePasswordDto> changePasswordValidator,
        IValidator<ForgotPasswordDto> forgotPasswordValidator,
        IValidator<ResetPasswordDto> resetPasswordValidator,
        IValidator<RegisterCustomerDto> registerCustomerValidator
        ) : IAuthService
    {
        private const int TokenExpiryMinutes = 15;

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
        {
            await loginValidator.ValidateAndThrowAsync(dto, ct);

            var user = await unitOfWork.Users.GetByEmailAsync(dto.Email.Trim(), ct)
                ?? throw new UnAuthorizedException("Invalid email or password.");

            if (!user.IsActive)
            {
                throw new UnAuthorizedException("Account is deactivated.");
            }

            if (!passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            {
                throw new UnAuthorizedException("Invalid email or password.");
            }

            var (token, _) = tokenService.CreateToken(user);
            var roleName = user.Role?.Name.ToString() ?? string.Empty;

            return new AuthResponseDto(
                Token: token,
                FullName: user.FullName,
                Email: user.Email,
                Role: roleName,
                MustChangePassword: user.MustChangePassword
            );
        }

        public async Task ChangePasswordAsync(int userId, ChangePasswordDto dto, CancellationToken ct = default)
        {
            await changePasswordValidator.ValidateAndThrowAsync(dto, ct);

            var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
                ?? throw new NotFoundException($"User with ID {userId} was not found.");

            if (!passwordHasher.VerifyPassword(dto.CurrentPassword, user.PasswordHash))
            {
                throw new BadRequestException("Current password is incorrect.");
            }

            if (passwordHasher.VerifyPassword(dto.NewPassword, user.PasswordHash))
            {
                throw new BadRequestException("New password must be different from the current password.");
            }

            user.PasswordHash = passwordHasher.HashPassword(dto.NewPassword);
            user.MustChangePassword = false;

            unitOfWork.Users.Update(user);
            await unitOfWork.CompleteAsync(ct);
        }

        public async Task RequestPasswordResetAsync(ForgotPasswordDto dto, CancellationToken ct = default)
        {
            await forgotPasswordValidator.ValidateAndThrowAsync(dto, ct);

            var normalizedEmail = dto.Email.Trim();

            // Anti-enumeration: return normally if the email does not exist or the account is inactive.
            var user = await unitOfWork.Users.GetByEmailAsync(normalizedEmail, ct);
            if (user is null || !user.IsActive)
            {
                return;
            }

            var nowUtc = DateTime.UtcNow;

            await unitOfWork.PasswordResetTokens.InvalidateActiveTokensForUserAsync(user.Id, nowUtc, ct);

            var rawToken = GenerateSecureToken();
            var tokenHash = ComputeSha256Hash(rawToken);

            var resetToken = new PasswordResetToken
            {
                UserId = user.Id,
                TokenHash = tokenHash,
                ExpiresAt = nowUtc.AddMinutes(TokenExpiryMinutes),
                CreatedAt = nowUtc
            };

            await unitOfWork.PasswordResetTokens.AddAsync(resetToken, ct);
            await unitOfWork.CompleteAsync(ct);

            var resetBaseUrl = (configuration["EmailSettings:ResetPasswordBaseUrl"]
                ?? configuration["EmailSettings:TrackingBaseUrl"]
                ?? "http://localhost:4200/auth/reset-password").TrimEnd('/');

            var resetLink =
                $"{resetBaseUrl}?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(rawToken)}";

            var subject = "TruckTrack - Reset Your Password";
            var body = $"""
                <p>Hello {WebUtility.HtmlEncode(user.FullName)},</p>
                <p>We received a request to reset your password. Click the link below to set a new password:</p>
                <p><a href="{resetLink}">Reset Password</a></p>
                <p>This link will expire in {TokenExpiryMinutes} minutes and can only be used once.</p>
                <p>If you did not request this, you can safely ignore this email.</p>
                """;

            await emailService.SendPasswordResetEmailAsync(
                user.Email,
                user.FullName,
                resetLink,
                TokenExpiryMinutes,
                ct);
        }

        public async Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default)
        {
            await resetPasswordValidator.ValidateAndThrowAsync(dto, ct);

            var normalizedEmail = dto.Email.Trim();
            var tokenHash = ComputeSha256Hash(dto.Token.Trim());

            var resetToken = await unitOfWork.PasswordResetTokens.GetByTokenHashAsync(tokenHash, ct);
            if (resetToken is null
                || !resetToken.IsActive
                || resetToken.User is null
                || !resetToken.User.IsActive
                || !string.Equals(resetToken.User.Email, normalizedEmail, StringComparison.OrdinalIgnoreCase))
            {
                throw new BadRequestException("Invalid or expired password reset token.");
            }

            if (passwordHasher.VerifyPassword(dto.NewPassword, resetToken.User.PasswordHash))
            {
                throw new BadRequestException("New password must be different from the current password.");
            }

            resetToken.User.PasswordHash = passwordHasher.HashPassword(dto.NewPassword);
            resetToken.User.MustChangePassword = false;
            resetToken.UsedAt = DateTime.UtcNow;

            unitOfWork.Users.Update(resetToken.User);
            unitOfWork.PasswordResetTokens.Update(resetToken);
            await unitOfWork.CompleteAsync(ct);
        }

        private static string GenerateSecureToken()
        {
            var bytes = new byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Convert.ToBase64String(bytes)
                .Replace('+', '-')
                .Replace('/', '_')
                .TrimEnd('=');
        }

        private static string ComputeSha256Hash(string input)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        public async Task<AuthResponseDto> RegisterCustomerAsync(
    RegisterCustomerDto dto,
    CancellationToken ct = default)
        {
            await registerCustomerValidator.ValidateAndThrowAsync(dto, ct);

            var normalizedEmail = dto.Email.Trim().ToLowerInvariant();

            if (await unitOfWork.Users.EmailExistsAsync(normalizedEmail))
            {
                throw new ConflictException("An account with this email is already registered.");
            }

            var customerRole = await unitOfWork.Users.GetRoleByTypeAsync(RoleType.Customer)
                ?? throw new InvalidOperationException("Customer role is not configured in the database.");

            var user = new User
            {
                RoleId = customerRole.Id,
                FullName = dto.FullName.Trim(),
                Email = normalizedEmail,
                PhoneNumber = string.IsNullOrWhiteSpace(dto.PhoneNumber) ? string.Empty : dto.PhoneNumber.Trim(),
                PasswordHash = passwordHasher.HashPassword(dto.Password),
                IsActive = true,
                MustChangePassword = false
            };

            await unitOfWork.Users.AddAsync(user);
            await unitOfWork.CompleteAsync();

            user.Role = customerRole;
            var (token, _) = tokenService.CreateToken(user);

            return new AuthResponseDto(
                Token: token,
                FullName: user.FullName,
                Email: user.Email,
                Role: customerRole.Name.ToString(),
                MustChangePassword: false
            );
        }
    }
}