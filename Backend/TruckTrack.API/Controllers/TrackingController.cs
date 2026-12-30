using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TrackingController(ILocationTrackingService locationTrackingService) : ControllerBase
{
    // FR-16 & FR-17: Driver (or GPS simulator authenticated as driver) sends a location ping for an InTransit trip
    [HttpPost("pings")]
    [Authorize(Roles = nameof(RoleType.Driver))]
    public async Task<ActionResult<LocationPingResponseDto>> RecordPing(
        [FromBody] LocationPingRequestDto dto,
        CancellationToken ct)
    {
        var driverId = GetCurrentUserId();
        var response = await locationTrackingService.RecordPingAsync(driverId, dto, ct);
        return Ok(response);
    }

    // FR-18: Dispatchers and Admins view the latest location of all trucks currently InTransit
    [HttpGet("live")]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Dispatcher)}")]
    public async Task<ActionResult<List<LiveTruckUpdateDto>>> GetLatestActiveLocations(
        CancellationToken ct)
    {
        var locations = await locationTrackingService.GetLatestActiveLocationsAsync(ct);
        return Ok(locations);
    }

    // FR-14: Route history (saved pings) for a specific trip
    [HttpGet("trips/{tripId:int}/route")]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Dispatcher)},{nameof(RoleType.Driver)}")]
    public async Task<ActionResult<List<LocationPingResponseDto>>> GetTripRouteHistory(
         int tripId,
         CancellationToken ct)
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();
        var route = await locationTrackingService.GetTripRouteHistoryAsync(tripId, userId, role, ct);
        return Ok(route);
    }
    private int GetCurrentUserId()
    {
        var claimValue = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("userId");

        if (!int.TryParse(claimValue, out var userId) || userId <= 0)
        {
            throw new UnAuthorizedException("Invalid or missing user identifier in token.");
        }

        return userId;
    }

    private RoleType GetCurrentUserRole()
    {
        var roleValue = User.FindFirstValue(ClaimTypes.Role)
            ?? User.FindFirstValue("role");

        if (string.IsNullOrWhiteSpace(roleValue) ||
            !Enum.TryParse<RoleType>(roleValue, ignoreCase: true, out var role))
        {
            throw new UnAuthorizedException("Invalid or missing role claim in token.");
        }

        return role;
    }
}