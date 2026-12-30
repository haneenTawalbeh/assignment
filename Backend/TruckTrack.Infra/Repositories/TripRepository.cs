using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class TripRepository(AppDbContext context)
        : GenericRepository<Trip>(context), ITripRepository
    {
        // Gets a trip with its truck, driver, ordered stops, location pings, and alerts.
        public async Task<Trip?> GetTripWithDetailsAsync(
            int tripId, bool track = false, CancellationToken ct = default)
        {
            IQueryable<Trip> q = _db.Trips
                .Include(t => t.Truck)
                .Include(t => t.Driver)
                .Include(t => t.TripStops.OrderBy(s => s.Sequence))
                    .ThenInclude(s => s.Zone)
                .Include(t => t.LocationPings)
                .Include(t => t.Alerts)
                .AsSplitQuery();

            if (!track) q = q.AsNoTracking();
            return await q.FirstOrDefaultAsync(t => t.Id == tripId, ct);
        }
        // Gets a trip and its details using the tracking token.
        public Task<Trip?> GetByTrackingTokenAsync(
            string token, CancellationToken ct = default) =>
            _db.Trips
                .AsNoTracking()
                .Include(t => t.Truck)
                .Include(t => t.Driver)
                .Include(t => t.TripStops.OrderBy(s => s.Sequence))
                    .ThenInclude(s => s.Zone)
                .FirstOrDefaultAsync(t => t.TrackingToken == token, ct);

        // Checks whether a trip reference already exists.
        public Task<bool> ExistsByReferenceAsync(
            string reference, CancellationToken ct = default) =>
            _db.Trips.AnyAsync(t => t.Reference == reference, ct);

        private static readonly TripStatus[] ActiveStatuses =
            [TripStatus.Dispatched, TripStatus.InTransit];

        // Gets trips with Dispatched or InTransit status.
        public async Task<List<Trip>> GetActiveTripsAsync(
            CancellationToken ct = default) =>
              await _db.Trips
                  .AsNoTracking()
                  .AsSplitQuery()
                  .Where(t => ActiveStatuses.Contains(t.Status))
                  .Include(t => t.Truck)
                  .Include(t => t.Driver)
                  .Include(t => t.TripStops.OrderBy(ts => ts.Sequence))
                      .ThenInclude(ts => ts.Zone)
                  .ToListAsync(ct);
        // Checks whether a truck is assigned to an active trip.
        public Task<bool> IsTruckAssignedToActiveTripAsync(
            int truckId,
            int? excludeTripId = null,
            CancellationToken ct = default) =>
            _db.Trips.AnyAsync(t =>
                t.TruckId == truckId &&
                (excludeTripId == null || t.Id != excludeTripId) &&
                ActiveStatuses.Contains(t.Status), ct);

        // Checks whether a driver is assigned to an active trip.
        public Task<bool> IsDriverAssignedToActiveTripAsync(
            int driverId,
            int? excludeTripId = null,
            CancellationToken ct = default) =>
            _db.Trips.AnyAsync(t =>
                t.DriverId == driverId &&
                (excludeTripId == null || t.Id != excludeTripId) &&
                ActiveStatuses.Contains(t.Status), ct);

        // Converts a DateTime value to UTC.
        private static DateTime ToUtc(DateTime d) => d.Kind switch
        {
            DateTimeKind.Utc => d,
            DateTimeKind.Local => d.ToUniversalTime(),
            _ => DateTime.SpecifyKind(d, DateTimeKind.Utc)
        };

        // Gets trips with search, filters, sorting, and pagination.
        public async Task<(List<Trip> Items, int TotalCount)> GetTripsAsync(
            TripQueryDto query, CancellationToken ct = default)
        {
            var tripsQuery = _db.Trips.AsNoTracking();

            // Search by Reference or Customer Name (case-insensitive)
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.Trim();
                var pattern = $"%{search}%";

                tripsQuery = tripsQuery.Where(t =>
                    EF.Functions.ILike(t.Reference, pattern) ||
                    EF.Functions.ILike(t.CustomerName, pattern));
            }

            // Filter by trip status.
            if (query.Status.HasValue)
            {
                tripsQuery = tripsQuery.Where(t =>
                    t.Status == query.Status.Value);
            }

            // Filter by customer.
            if (query.CustomerId.HasValue)
            {
                tripsQuery = tripsQuery.Where(t =>
                    t.CustomerId == query.CustomerId.Value);
            }

            // Filter by driver.
            if (query.DriverId.HasValue)
            {
                tripsQuery = tripsQuery.Where(t =>
                    t.DriverId == query.DriverId.Value);
            }

            // Filter by truck.
            if (query.TruckId.HasValue)
            {
                tripsQuery = tripsQuery.Where(t =>
                    t.TruckId == query.TruckId.Value);
            }

            // Filter by planned start date range.
            if (query.StartDate.HasValue)
            {
                var from = ToUtc(query.StartDate.Value.Date);   
                tripsQuery = tripsQuery.Where(t => t.PlannedStart >= from);
            }

            if (query.EndDate.HasValue)
            {
                var toExclusive = ToUtc(query.EndDate.Value.Date).AddDays(1);
                tripsQuery = tripsQuery.Where(t => t.PlannedStart < toExclusive);
            }

            // Get total count before pagination.
            var totalCount = await tripsQuery.CountAsync(ct);

            // Sorts trips based on the selected field and direction.
            tripsQuery = query.SortBy switch
            {
                TripSortBy.ExpectedArrival =>
                    query.SortDescending
                        ? tripsQuery.OrderByDescending(t => t.ExpectedArrival)
                                    .ThenBy(t => t.Id)
                        : tripsQuery.OrderBy(t => t.ExpectedArrival)
                                    .ThenBy(t => t.Id),

                TripSortBy.Reference =>
                    query.SortDescending
                        ? tripsQuery.OrderByDescending(t => t.Reference)
                                    .ThenBy(t => t.Id)
                        : tripsQuery.OrderBy(t => t.Reference)
                                    .ThenBy(t => t.Id),

                TripSortBy.Status =>
                    query.SortDescending
                        ? tripsQuery.OrderByDescending(t => t.Status)
                                    .ThenBy(t => t.Id)
                        : tripsQuery.OrderBy(t => t.Status)
                                    .ThenBy(t => t.Id),

                _ =>
                    query.SortDescending
                        ? tripsQuery.OrderByDescending(t => t.PlannedStart)
                                    .ThenBy(t => t.Id)
                        : tripsQuery.OrderBy(t => t.PlannedStart)
                                    .ThenBy(t => t.Id)
            };

            // Validates and limits pagination values.
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize < 1
                ? 10
                : Math.Min(query.PageSize, 50);


            // Applies pagination and returns the trips.
            var trips = await tripsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (trips, totalCount);
        }

        // Gets trips in a planned-start range for the report (no pings, they are loaded separately).
        public async Task<List<Trip>> GetTripsForReportAsync(
            DateTime fromUtc, DateTime toUtcExclusive, CancellationToken ct = default) =>
            await _db.Trips
                .AsNoTracking()
                .AsSplitQuery()
                .Where(t => t.PlannedStart >= fromUtc && t.PlannedStart < toUtcExclusive)
                .Include(t => t.Truck)
                .Include(t => t.Driver)
                .Include(t => t.Alerts)
                .OrderBy(t => t.PlannedStart)
                .ThenBy(t => t.Id)
                .ToListAsync(ct);

        // Checks whether a truck has any trips.
        public Task<bool> TruckHasTripsAsync(
           int truckId,
           CancellationToken ct = default) =>
           _db.Trips
               .AsNoTracking()
               .AnyAsync(t => t.TruckId == truckId, ct);
    }
}
