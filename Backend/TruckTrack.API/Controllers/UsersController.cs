using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;
using TruckTrack.API.Extensions;

namespace TruckTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController(
    IUserService userService,
    IFileStorageService fileStorageService) : ControllerBase
{
    private const string AdminRole = nameof(RoleType.Admin);

    // FR-01: Admin creates a new user account with a temporary password
    [HttpPost]
    [Authorize(Roles = AdminRole)]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserProfileDto>> CreateUser(
        [FromBody] RegisterUserDto dto,
        CancellationToken ct)
    {
        var createdUser = await userService.CreateUserAsync(dto, ct);
        return CreatedAtAction(nameof(GetUserById), new { id = createdUser.Id }, createdUser);
    }

    // FR-06: Admin lists users with pagination, search, and sorting
    [HttpGet]
    [Authorize(Roles = AdminRole)]
    [ProducesResponseType(typeof(PagedResultDto<UserProfileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<UserProfileDto>>> GetUsers(
        [FromQuery] QueryParamsDto queryParams,
        CancellationToken ct)
    {
        var result = await userService.GetUsersAsync(queryParams, ct);
        return Ok(result);
    }

    // Get current logged-in user's profile
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> GetCurrentUser(CancellationToken ct)
    {
        var currentUserId = User.GetRequiredUserId();
        var user = await userService.GetUserByIdAsync(currentUserId, ct);
        return Ok(user);
    }

    // Get user by ID (Admin can view any user; non-admin can only view their own profile)
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> GetUserById(int id, CancellationToken ct)
    {
        EnsureOwnerOrAdmin(id);
        var user = await userService.GetUserByIdAsync(id, ct);
        return Ok(user);
    }

    // FR-05: Edit user profile (own profile, or Admin)
    [HttpPut("{id:int}/profile")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(
        int id,
        [FromBody] UpdateProfileDto dto,
        CancellationToken ct)
    {
        EnsureOwnerOrAdmin(id);
        var updatedUser = await userService.UpdateProfileAsync(id, dto, ct);
        return Ok(updatedUser);
    }

    // FR-05: Upload and update user profile photo
    [HttpPatch("{id:int}/photo")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> UpdateProfilePhoto(
        int id,
        [FromForm] UpdateProfilePhotoForm form,
        CancellationToken ct)
    {
        EnsureOwnerOrAdmin(id);

        var file = form?.File;
        if (file is null || file.Length == 0)
        {
            throw new BadRequestException("Profile photo file is required.");
        }

        var existingUser = await userService.GetUserByIdAsync(id, ct);
        var oldPhotoUrl = existingUser.PhotoUrl;

        await using var stream = file.OpenReadStream();
        var photoUrl = await fileStorageService.SaveFileAsync(
            stream,
            file.FileName,
            file.Length,
            "profiles",
            ct);

        try
        {
            var updatedUser = await userService.UpdateProfilePhotoAsync(id, photoUrl, ct);

            if (!string.IsNullOrWhiteSpace(oldPhotoUrl) &&
                !string.Equals(oldPhotoUrl, photoUrl, StringComparison.OrdinalIgnoreCase))
            {
                await fileStorageService.DeleteFileAsync(oldPhotoUrl, ct);
            }

            return Ok(updatedUser);
        }
        catch
        {
            await fileStorageService.DeleteFileAsync(photoUrl, ct);
            throw;
        }
    }

    [HttpDelete("{id:int}/photo")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> DeleteProfilePhoto(
    int id,
    CancellationToken ct)
    {
        EnsureOwnerOrAdmin(id);

        var user = await userService.GetUserByIdAsync(id, ct);
        var oldPhotoUrl = user.PhotoUrl;

        var updatedUser = await userService.RemoveProfilePhotoAsync(id, ct);

        if (!string.IsNullOrWhiteSpace(oldPhotoUrl))
        {
            await fileStorageService.DeleteFileAsync(oldPhotoUrl, ct);
        }

        return Ok(updatedUser);
    }

    [HttpPatch("{id:int}/email")]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<UserProfileDto>> ChangeEmail(
        int id,
        [FromBody] ChangeEmailDto dto,
        CancellationToken ct)
    {
        EnsureOwnerOrAdmin(id);
        var updatedUser = await userService.ChangeEmailAsync(id, dto, ct);
        return Ok(updatedUser);
    }

    // FR-06: Admin changes a user's role
    [HttpPatch("{id:int}/role")]
    [Authorize(Roles = AdminRole)]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> ChangeUserRole(
        int id,
        [FromBody] ChangeUserRoleDto dto,
        CancellationToken ct)
    {
        var updatedUser = await userService.ChangeUserRoleAsync(id, dto, User.GetRequiredUserId(), ct);
        return Ok(updatedUser);
    }

    // Get available drivers for trip assignment (FR-11)
    [HttpGet("drivers")]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(typeof(List<UserProfileDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserProfileDto>>> GetAvailableDrivers(
        CancellationToken ct)
    {
        var drivers = await userService.GetAvailableDriversAsync(ct);
        return Ok(drivers);
    }

    // FR-06: Admin activates/deactivates a user account
    [HttpPatch("{id:int}/toggle-status")]
    [Authorize(Roles = AdminRole)]
    [ProducesResponseType(typeof(UserProfileDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserProfileDto>> ToggleUserStatus(
        int id,
        CancellationToken ct)
    {
        var updatedUser = await userService.ToggleUserStatusAsync(id, User.GetRequiredUserId(), ct);
        return Ok(updatedUser);
    }

    private void EnsureOwnerOrAdmin(int targetUserId)
    {
        var currentUserId = User.GetRequiredUserId();
        var isAdmin = User.IsInRole(AdminRole);

        if (!isAdmin && currentUserId != targetUserId)
        {
            throw new ForbiddenException("You are not allowed to access or modify another user's data.");
        }
    }
}

public sealed class UpdateProfilePhotoForm
{
    public IFormFile? File { get; set; }
}