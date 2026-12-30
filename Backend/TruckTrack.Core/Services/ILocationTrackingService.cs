using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Services
{
    public interface ILocationTrackingService
    {
        Task<LocationPingResponseDto> RecordPingAsync(
            int driverId,
            LocationPingRequestDto dto,
            CancellationToken ct = default);

        Task<List<LiveTruckUpdateDto>> GetLatestActiveLocationsAsync(
            CancellationToken ct = default);

        Task<List<LocationPingResponseDto>> GetTripRouteHistoryAsync(
            int tripId,
            int currentUserId,
            RoleType currentUserRole,
            CancellationToken ct = default);
    }
}