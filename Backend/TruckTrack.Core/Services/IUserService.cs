
using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.DTOs.Common;

namespace TruckTrack.Core.Services;

public interface IUserService
{
    // FR-01: Admin creates a new user account with a temporary password (MustChangePassword = true)
    Task<UserProfileDto> CreateUserAsync(RegisterUserDto dto, CancellationToken ct = default);

    // FR-06: Admin lists and searches users with server-side pagination and sorting
    Task<PagedResultDto<UserProfileDto>> GetUsersAsync(QueryParamsDto queryParams, CancellationToken ct = default);

    // FR-05 & FR-06: Get user details by ID
    Task<UserProfileDto> GetUserByIdAsync(int userId, CancellationToken ct = default);

    // FR-05: User updates their own profile details
    Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken ct = default);

    // FR-05: User uploads/updates their profile photo
    Task<UserProfileDto> UpdateProfilePhotoAsync(int userId, string photoUrl, CancellationToken ct = default);

    // FR-06: Admin changes an existing user's role
    Task<UserProfileDto> ChangeUserRoleAsync(int userId, ChangeUserRoleDto dto, int? actorUserId = null, CancellationToken ct = default);

    // FR-06: Admin activates or deactivates a user account
    Task<UserProfileDto> ToggleUserStatusAsync(int userId, int? actorUserId = null, CancellationToken ct = default);

    // Remove the user's profile photo
    Task<UserProfileDto> RemoveProfilePhotoAsync(int userId, CancellationToken ct = default);

    // Change user's email
    Task<UserProfileDto> ChangeEmailAsync(int userId, ChangeEmailDto dto, CancellationToken ct = default);

    Task<List<UserProfileDto>> GetAvailableDriversAsync(CancellationToken ct = default);
}
