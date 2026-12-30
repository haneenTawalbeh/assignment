using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class TripStopRepository(AppDbContext context)
        : GenericRepository<TripStop>(context), ITripStopRepository
    {
        // Gets all stops for a trip ordered by sequence.
        public async Task<List<TripStop>> GetByTripIdOrderedAsync(
             int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Where(ts => ts.TripId == tripId)
                .Include(ts => ts.Zone)
                .OrderBy(ts => ts.Sequence);

            if (!track) q = q.AsNoTracking();
            return await q.ToListAsync(ct);
        }
        // Gets all arrived stops for a trip.
        public async Task<List<TripStop>> GetArrivedStopsAsync(
            int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Where(ts => ts.TripId == tripId && ts.ArrivedAt != null)
                .Include(ts => ts.Zone)
                .OrderBy(ts => ts.Sequence);

            if (!track) q = q.AsNoTracking();
            return await q.ToListAsync(ct);
        }
        // Gets Delivery stops that are missing proof of delivery.
        public async Task<List<TripStop>> GetStopsWithoutProofAsync(
            int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Where(ts =>
                    ts.TripId == tripId &&
                    ts.Zone!.Type == ZoneType.Delivery &&
                    (string.IsNullOrWhiteSpace(ts.ReceiverName) ||
                    string.IsNullOrWhiteSpace(ts.PodPhotoUrl)))
                .Include(ts => ts.Zone)
                .OrderBy(ts => ts.Sequence);

            if (!track) q = q.AsNoTracking();
            return await q.ToListAsync(ct);
        }
        // Gets all pending stops for a trip.
        public async Task<List<TripStop>> GetPendingStopsAsync(
            int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Where(ts => ts.TripId == tripId && ts.ArrivedAt == null)
                .Include(ts => ts.Zone)
                .OrderBy(ts => ts.Sequence);

            if (!track) q = q.AsNoTracking();
            return await q.ToListAsync(ct);
        }
        // Gets a specific stop with its zone.
        public async Task<TripStop?> GetStopWithZoneAsync(
            int tripId, int stopId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Include(ts => ts.Zone)
                .Where(ts => ts.TripId == tripId && ts.Id == stopId);

            if (!track)
                q = q.AsNoTracking();

            return await q.FirstOrDefaultAsync(ct);
        }
        // Gets the next pending stop based on sequence.
        public async Task<TripStop?> GetNextPendingStopAsync(
            int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<TripStop> q = _db.TripStops
                .Where(ts => ts.TripId == tripId && ts.ArrivedAt == null)
                .Include(ts => ts.Zone)
                .OrderBy(ts => ts.Sequence);

            if (!track)
                q = q.AsNoTracking();

            return await q.FirstOrDefaultAsync(ct);
        }
        // Checks whether all Delivery stops have proof of delivery.
        public async Task<bool> AreAllStopsCompletedAsync(
            int tripId, CancellationToken ct = default)
        {
            var deliveryStops = _db.TripStops
                .Where(ts =>
                    ts.TripId == tripId &&
                    ts.Zone!.Type == ZoneType.Delivery);

            var hasDeliveryStops = await deliveryStops.AnyAsync(ct);

            if (!hasDeliveryStops)
                return false;

            return !await deliveryStops.AnyAsync(ts =>
                string.IsNullOrWhiteSpace(ts.ReceiverName) ||
                string.IsNullOrWhiteSpace(ts.PodPhotoUrl), ct);
        }

    }
}
