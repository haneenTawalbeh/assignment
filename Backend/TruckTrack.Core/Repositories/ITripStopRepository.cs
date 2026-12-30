using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface ITripStopRepository : IGenericRepository<TripStop>
    {

        Task<List<TripStop>> GetByTripIdOrderedAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<List<TripStop>> GetArrivedStopsAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<List<TripStop>> GetStopsWithoutProofAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<List<TripStop>> GetPendingStopsAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<TripStop?> GetStopWithZoneAsync(
            int tripId, int stopId, bool track = false, CancellationToken ct = default);

        Task<TripStop?> GetNextPendingStopAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<bool> AreAllStopsCompletedAsync(
            int tripId, CancellationToken ct = default);
    }
}
