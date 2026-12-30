using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Services;

public interface ITripReplayService
{
    Task<TripReplayResponseDto> GetReplayAsync(
        int tripId,
        CancellationToken cancellationToken = default);
}