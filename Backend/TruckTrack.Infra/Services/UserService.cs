using FluentValidation;
using TruckTrack.Core.Auth;
using TruckTrack.Core.DTOs.Auth;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Security;
using TruckTrack.Core.Services;
using TruckTrack.Infra.Repositories;

namespace TruckTrack.Infra.Services;

public class UserService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IValidator<RegisterUserDto> registerUserValidator,
    IValidator<UpdateProfileDto> updateProfileValidator,
    IValidator<ChangeUserRoleDto> changeUserRoleValidator,
    IAuditService auditService
    ) : IUserService
{
    public async Task<UserProfileDto> CreateUserAsync(RegisterUserDto dto, CancellationToken ct = default)
    {
        await registerUserValidator.ValidateAndThrowAsync(dto, ct);

        var normalizedEmail = dto.Email.Trim();
        if (await unitOfWork.Users.EmailExistsAsync(normalizedEmail, ct))
        {
            throw new ConflictException($"A user with email '{normalizedEmail}' already exists.");
        }

        var role = await unitOfWork.Users.GetRoleByTypeAsync(dto.Role, ct)
            ?? throw new NotFoundException($"Role '{dto.Role}' was not found.");

        var passwordHash = passwordHasher.HashPassword(dto.TemporaryPassword);
        var user = dto.ToEntity(role.Id, passwordHash);
        user.RoleId = role.Id;
        user.Role = role;

        await unitOfWork.Users.AddAsync(user, ct);
        await unitOfWork.CompleteAsync(ct);

        return user.ToUserProfileDto();
    }

    public async Task<PagedResultDto<UserProfileDto>> GetUsersAsync(QueryParamsDto queryParams, CancellationToken ct = default)
    {
        var pagedUsers = await unitOfWork.Users.GetPagedUsersAsync(queryParams, ct);

        var items = pagedUsers.Items
            .Select(u => u.ToUserProfileDto())
            .ToList();

        return new PagedResultDto<UserProfileDto>(
            Items: items,
            TotalCount: pagedUsers.TotalCount,
            PageNumber: pagedUsers.PageNumber,
            PageSize: pagedUsers.PageSize
        );
    }

    public async Task<UserProfileDto> GetUserByIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        return user.ToUserProfileDto();
    }

    public async Task<UserProfileDto> UpdateProfilePhotoAsync(int userId, string photoUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(photoUrl))
        {
            throw new BadRequestException("Profile photo URL cannot be empty.");
        }

        var trimmedUrl = photoUrl.Trim();
        var isValidHttpUrl = Uri.TryCreate(trimmedUrl, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        var isRelativePath = trimmedUrl.StartsWith('/') || trimmedUrl.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase);

        if (!isValidHttpUrl && !isRelativePath)
        {
            throw new BadRequestException("Profile photo URL must be a valid HTTP or HTTPS URL or relative path.");
        }

        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        user.PhotoUrl = trimmedUrl;

        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);

        return user.ToUserProfileDto();
    }

    public async Task<UserProfileDto> UpdateProfileAsync(int userId, UpdateProfileDto dto, CancellationToken ct = default)
    {
        await updateProfileValidator.ValidateAndThrowAsync(dto, ct);

        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        user.ApplyUpdate(dto);

        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);

        return user.ToUserProfileDto();
    }

    public async Task<UserProfileDto> RemoveProfilePhotoAsync(
    int userId, CancellationToken ct = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        user.PhotoUrl = null;

        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);

        return user.ToUserProfileDto();
    }

    public async Task<UserProfileDto> ChangeUserRoleAsync(
        int userId, ChangeUserRoleDto dto, int? actorUserId = null, CancellationToken ct = default)
    {
        await changeUserRoleValidator.ValidateAndThrowAsync(dto, ct);

        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        var role = await unitOfWork.Users.GetRoleByTypeAsync(dto.Role, ct)
            ?? throw new NotFoundException($"Role '{dto.Role}' was not found.");

        var oldRole = user.Role.Name;

        user.RoleId = role.Id;
        user.Role = role;

        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);

        await auditService.RecordAsync(
            userId: actorUserId,
            action: AuditAction.UserRoleChanged.ToString(),
            entityName: AuditEntity.User.ToString(),
            entityId: user.Id.ToString(),
            details: $"Role changed from {oldRole} to {role.Name}");

        return user.ToUserProfileDto();
    }
    public async Task<UserProfileDto> ChangeEmailAsync(int userId, ChangeEmailDto dto, CancellationToken ct = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        var email = dto.Email.Trim();
        var changed = !string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase);

        if (changed && await unitOfWork.Users.EmailExistsAsync(email, ct))
            throw new ConflictException($"A user with email '{email}' already exists.");

        user.Email = email;
        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);
        return user.ToUserProfileDto();
    }

    public async Task<UserProfileDto> ToggleUserStatusAsync(
        int userId, int? actorUserId = null, CancellationToken ct = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRoleAsync(userId, ct)
            ?? throw new NotFoundException($"User with ID {userId} was not found.");

        user.IsActive = !user.IsActive;

        unitOfWork.Users.Update(user);
        await unitOfWork.CompleteAsync(ct);

        var action = user.IsActive ? AuditAction.UserActivated : AuditAction.UserDeactivated;

        await auditService.RecordAsync(
            userId: actorUserId,
            action: action.ToString(),
            entityName: AuditEntity.User.ToString(),
            entityId: user.Id.ToString(),
            details: $"Account {(user.IsActive ? "activated" : "deactivated")} for {user.Email}");

        return user.ToUserProfileDto();
    }

    public async Task<List<UserProfileDto>> GetAvailableDriversAsync(
    CancellationToken ct = default)
    {
        var drivers = await unitOfWork.Users.GetDriversAsync(ct);

        var availableDrivers = new List<UserProfileDto>();

        foreach (var driver in drivers)
        {
            var isBusy = await unitOfWork.Trips
                .IsDriverAssignedToActiveTripAsync(driver.Id, null, ct);

            if (!isBusy)
            {
                availableDrivers.Add(driver.ToUserProfileDto());
            }
        }

        return availableDrivers;
    }
}