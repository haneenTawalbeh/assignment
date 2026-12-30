
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs.Auth;

namespace TruckTrack.Core.Services
{
    public interface IAuthService
    {
        // FR-02: Authenticate user with email and password, return JWT and user auth info
        Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default);

        // FR-01: Change password (including forced change on first login when MustChangePassword is true)
        Task ChangePasswordAsync(int userId, ChangePasswordDto dto, CancellationToken ct = default);
        Task RequestPasswordResetAsync(ForgotPasswordDto dto, CancellationToken ct = default);
        Task ResetPasswordAsync(ResetPasswordDto dto, CancellationToken ct = default);
        Task<AuthResponseDto> RegisterCustomerAsync(RegisterCustomerDto dto, CancellationToken ct = default);
    }
}