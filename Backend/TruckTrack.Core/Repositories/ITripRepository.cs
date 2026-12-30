using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface ITripRepository : IGenericRepository<Trip>
    {
        Task<Trip?> GetTripWithDetailsAsync(
            int tripId, bool track = false, CancellationToken ct = default);

        Task<Trip?> GetByTrackingTokenAsync(
            string token, CancellationToken ct = default);

        Task<bool> ExistsByReferenceAsync(
            string reference, CancellationToken ct = default);

        Task<List<Trip>> GetActiveTripsAsync(
            CancellationToken ct = default);

        Task<bool> IsTruckAssignedToActiveTripAsync(
            int truckId, int? excludeTripId = null, CancellationToken ct = default);

        Task<bool> IsDriverAssignedToActiveTripAsync(
            int driverId, int? excludeTripId = null, CancellationToken ct = default);

        Task<(List<Trip> Items, int TotalCount)> GetTripsAsync(
            TripQueryDto query, CancellationToken ct = default);

        // Trips planned between fromUtc (included) and toUtcExclusive (excluded),
        // with truck, driver and alerts, for the trip report (FR-28).
        Task<List<Trip>> GetTripsForReportAsync(
            DateTime fromUtc, DateTime toUtcExclusive, CancellationToken ct = default);

        Task<bool> TruckHasTripsAsync(int truckId, CancellationToken ct = default);
    }
}