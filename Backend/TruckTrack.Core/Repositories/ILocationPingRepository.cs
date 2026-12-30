
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface ILocationPingRepository : IGenericRepository<LocationPing>
    {
        Task<LocationPing?> GetLatestByTripIdAsync(
            int tripId,
            CancellationToken ct = default);

        Task<List<LocationPing>> GetRouteHistoryByTripIdAsync(
            int tripId,
            CancellationToken ct = default);

        Task<List<LocationPing>> GetLatestPingsForActiveTripsAsync(
            CancellationToken ct = default);

        // Light version of the pings (TripId, Latitude, Longitude, RecordedAt) of many trips,
        // ordered by trip then time. Used to calculate the distance travelled in reports.
        Task<List<LocationPing>> GetRoutePointsByTripIdsAsync(
            IReadOnlyCollection<int> tripIds,
            CancellationToken ct = default);
    }
}
