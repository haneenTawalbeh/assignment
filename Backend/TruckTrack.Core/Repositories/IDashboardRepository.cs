using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Repositories
{
    public interface IDashboardRepository
    {
        //trucks on the road count
        Task<int> CountTrucksOnRoadAsync(CancellationToken ct=default);
        //trips today or trips this month for specific driver
        Task<int> CountTripsPlannedBetweenAsync(DateTime fromUtc,DateTime toUtc,int? DriverId, CancellationToken ct=default);
        //Ontrip Rate for the last 30 days (admin & driver Dashboards)
        Task<(int deliveredCount, int deliveredOnTimeCount)> GetOnTimeRateAsync(int? driverId, DateTime sinceUtc, CancellationToken ct=default);
        
        Task<int> CountOpenAlertsAsync(CancellationToken ct=default);

        //for Dashboard charts and alretCount for Driver Dashboard
        Task<List<(DateOnly Day, int Count)>> GetDeliveredPerDayAsync(DateTime sinceUtc, DateTime? untilUtc = null, CancellationToken ct = default);

        Task<List<(AlertType Type, int Count)>> GetAlertCountsByTypeAsync(DateTime sinceUtc, int? driverId, CancellationToken ct = default);

    }
}
