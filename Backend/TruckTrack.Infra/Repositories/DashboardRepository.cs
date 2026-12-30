using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Dashboard;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class DashboardRepository(AppDbContext db) : IDashboardRepository
    {
        //trucks on the road count

        public Task<int> CountTrucksOnRoadAsync(CancellationToken ct = default)
        {
            return db.Trips.AsNoTracking().Where(t => t.Status == TripStatus.InTransit && t.TruckId != null)
                .Select(t => t.TruckId).Distinct().CountAsync(ct);
        }


        //trips today or trips this month for specific driver
        public Task<int> CountTripsPlannedBetweenAsync(DateTime fromUtc, DateTime toUtc, int? DriverId, CancellationToken ct = default)
        {
            var query = db.Trips.AsNoTracking().Where(t => t.PlannedStart >= fromUtc
            && t.PlannedStart < toUtc);

            if (DriverId.HasValue)
                query = query.Where(t => t.DriverId == DriverId.Value);

            return query.CountAsync(ct);
        }


        //Ontrip Rate for the last 30 days (admin & driver Dashboards)
        public async Task<(int deliveredCount, int deliveredOnTimeCount)> GetOnTimeRateAsync(int? driverId, DateTime sinceUtc, CancellationToken ct = default)
        {
            var query = db.Trips.AsNoTracking().Where(t => (t.Status == TripStatus.Delivered
            || t.Status == TripStatus.Completed)
            && t.DeliveredAt != null
            && t.DeliveredAt >= sinceUtc);

            if (driverId.HasValue)
                query = query.Where(t => t.DriverId == driverId.Value);


            var deliveredCount = await query.CountAsync(ct);
            var deliveredOnTimeCount = await query.CountAsync(t => t.DeliveredAt <= t.ExpectedArrival, ct);

            return (deliveredCount, deliveredOnTimeCount);


        }


        public Task<int> CountOpenAlertsAsync(CancellationToken ct = default)
        {
            return db.Alerts.AsNoTracking().CountAsync(a => a.Status == AlertStatus.Open, ct);
        }


        //for Dashboard charts and alretCount for Driver Dashboard
        public async Task<List<(DateOnly Day, int Count)>> GetDeliveredPerDayAsync(DateTime sinceUtc, DateTime? untilUtc = null, CancellationToken ct = default)
        {

            var query = db.Trips.AsNoTracking().Where(t => t.DeliveredAt != null
                 && t.DeliveredAt >= sinceUtc
                 && (t.Status == TripStatus.Completed
                 || t.Status == TripStatus.Delivered));

            if (untilUtc.HasValue)
                query = query.Where(t => t.DeliveredAt < untilUtc.Value);


            return await query.GroupBy(t => DateOnly.FromDateTime(t.DeliveredAt!.Value))
                .Select(g => new ValueTuple<DateOnly, int>(g.Key, g.Count()))
                .ToListAsync(ct);


        }

        public Task<List<(AlertType Type, int Count)>> GetAlertCountsByTypeAsync(DateTime sinceUtc, int? driverId, CancellationToken ct = default)
        {
            var query = db.Alerts.AsNoTracking().Where(a => a.CreatedAt >= sinceUtc);

            if (driverId.HasValue)
                query = query.Where(a => a.Trip != null && a.Trip.DriverId == driverId);

            return query.GroupBy(a => a.Type).Select(g => new ValueTuple<AlertType, int>(g.Key, g.Count()))
                .ToListAsync(ct);
        }

    }
}
