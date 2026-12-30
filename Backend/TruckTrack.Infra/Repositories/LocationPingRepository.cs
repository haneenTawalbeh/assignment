
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class LocationPingRepository(AppDbContext db)
        : GenericRepository<LocationPing>(db), ILocationPingRepository
    {
        public async Task<LocationPing?> GetLatestByTripIdAsync(
            int tripId,
            CancellationToken ct = default)
        {
            return await _db.LocationPings
                .Where(lp => lp.TripId == tripId)
                .OrderByDescending(lp => lp.RecordedAt)
                .FirstOrDefaultAsync(ct);
        }

        public async Task<List<LocationPing>> GetRouteHistoryByTripIdAsync(
            int tripId,
            CancellationToken ct = default)
        {
            return await _db.LocationPings
                .Where(lp => lp.TripId == tripId)
                .OrderBy(lp => lp.RecordedAt)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<LocationPing>> GetLatestPingsForActiveTripsAsync(
            CancellationToken ct = default)
        {
            var latestPingIds = _db.LocationPings
                .AsNoTracking()
                .Where(lp => lp.Trip.Status == TripStatus.InTransit)
                .GroupBy(lp => lp.TripId)
                .Select(g => g
                    .OrderByDescending(lp => lp.RecordedAt)
                    .ThenByDescending(lp => lp.Id)
                    .Select(lp => lp.Id)
                    .First());

            return await _db.LocationPings
                .AsNoTracking()
                .Include(lp => lp.Trip)
                    .ThenInclude(t => t.Truck)
                .Include(lp => lp.Trip)
                    .ThenInclude(t => t.Driver)
                .Include(lp => lp.Trip)
                    .ThenInclude(t => t.Alerts)
                .Where(lp => latestPingIds.Contains(lp.Id))
                .OrderByDescending(lp => lp.RecordedAt)
                .ThenByDescending(lp => lp.Id)
                .ToListAsync(ct);
        }

        public async Task<List<LocationPing>> GetRoutePointsByTripIdsAsync(
            IReadOnlyCollection<int> tripIds,
            CancellationToken ct = default)
        {
            return await _db.LocationPings
                .AsNoTracking()
                .Where(lp => tripIds.Contains(lp.TripId))
                .OrderBy(lp => lp.TripId)
                .ThenBy(lp => lp.RecordedAt)
                .ThenBy(lp => lp.Id)
                .Select(lp => new LocationPing
                {
                    Id = lp.Id,
                    TripId = lp.TripId,
                    Latitude = lp.Latitude,
                    Longitude = lp.Longitude,
                    RecordedAt = lp.RecordedAt
                })
                .ToListAsync(ct);
        }
    }
}