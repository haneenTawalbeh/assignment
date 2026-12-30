using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TruckTrack.Core.Enums;

namespace TruckTrack.API.Hubs;

[Authorize]
public class TrackingHub : Hub
{
    public const string DispatchersGroup = "dispatchers";

    public override async Task OnConnectedAsync()
    {
        var roleClaim = Context.User?.FindFirstValue(ClaimTypes.Role);

        if (Enum.TryParse<RoleType>(roleClaim, ignoreCase: true, out var role) &&
            (role == RoleType.Dispatcher || role == RoleType.Admin))
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, DispatchersGroup);
        }

        await base.OnConnectedAsync();
    }
}