using TruckTrack.Core.DTOs.Trips;

namespace TruckTrack.Core.Services
{
    public interface ITripStopService
    {
        Task<List<TripStopDto>> GetTripStopsAsync(int tripId, CancellationToken ct = default);
        Task<TripStopDto> GetTripStopByIdAsync(int tripId, int stopId, CancellationToken ct = default);
        Task ReorderStopsAsync(int tripId, List<int> stopIds, CancellationToken ct = default);
        Task<TripStopDto> MarkStopArrivedAsync(int tripId, int stopId, CancellationToken ct = default);
        Task<TripStopDto> SubmitProofOfDeliveryAsync(
            int tripId, int driverId, ProofOfDeliveryDto dto, string podPhotoUrl, CancellationToken ct = default);
    }
}
