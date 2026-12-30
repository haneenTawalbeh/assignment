using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Auth
{
    // Request payload used by an Admin to change an existing user's role (FR-06).
    public record ChangeUserRoleDto(
        RoleType Role
        );
}
