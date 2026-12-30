using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Tracking;

namespace TruckTrack.Core.Services
{
    public interface ILiveTrackingNotifier
    {
        Task BroadcastLocationUpdateAsync(LiveTruckUpdateDto update, CancellationToken cancellationToken = default);
        Task BroadcastAlertAsync(object alertPayload, CancellationToken cancellationToken = default);
    }
}
