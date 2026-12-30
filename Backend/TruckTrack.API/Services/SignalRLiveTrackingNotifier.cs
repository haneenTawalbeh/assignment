using Microsoft.AspNetCore.SignalR;
using TruckTrack.API.Hubs;
using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Services;

public class SignalRLiveTrackingNotifier(IHubContext<TrackingHub> hubContext) : ILiveTrackingNotifier
{
    public const string LocationUpdatedEvent = "LocationUpdated";
    public const string AlertCreatedEvent = "AlertCreated";

    public async Task BroadcastLocationUpdateAsync(LiveTruckUpdateDto update, CancellationToken cancellationToken = default)
    {
        await hubContext.Clients
            .Group(TrackingHub.DispatchersGroup)
            .SendAsync(LocationUpdatedEvent, update, cancellationToken);
    }

    public async Task BroadcastAlertAsync(object alertPayload, CancellationToken cancellationToken = default)
    {
        await hubContext.Clients
            .Group(TrackingHub.DispatchersGroup)
            .SendAsync(AlertCreatedEvent, alertPayload, cancellationToken);
    }
}