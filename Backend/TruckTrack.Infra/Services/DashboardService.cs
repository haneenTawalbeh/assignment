using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Dashboard;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class DashboardService(IDashboardRepository dashboardRepository) : IDashboardService
    {
        public async Task<DashboardDto> GetAdminDashboardAsync(CancellationToken ct = default)
        {
            var (nowUtc, todayStartUtc, thirtyDaysAgoUtc) = GetUtcDayContext();
            var tomorrowStartUtc = todayStartUtc.AddDays(1);
            var fourteenDaysStartUtc = todayStartUtc.AddDays(-13);


            var trucksOnRoad = await dashboardRepository.CountTrucksOnRoadAsync(ct);
            var tripsToday = await dashboardRepository.CountTripsPlannedBetweenAsync(todayStartUtc, tomorrowStartUtc, DriverId: null, ct);
            var (deliveredCount, deliveredOnTimeCount) = await dashboardRepository.GetOnTimeRateAsync(driverId: null, thirtyDaysAgoUtc, ct);
            var openAlert = await dashboardRepository.CountOpenAlertsAsync(ct);
            var deliveredTripsList = await dashboardRepository.GetDeliveredPerDayAsync(fourteenDaysStartUtc, tomorrowStartUtc, ct);
            var alertByTypeList = await dashboardRepository.GetAlertCountsByTypeAsync(thirtyDaysAgoUtc, driverId: null, ct);

            var kpis = new DashboardKpiDto(trucksOnRoad,
                tripsToday,
                CalculateOnTimeRatePercent(deliveredCount, deliveredOnTimeCount),
                openAlert);

            var deliveriesPerDay = FillDailyDeliveryCounts(
            DateOnly.FromDateTime(fourteenDaysStartUtc),
            DateOnly.FromDateTime(todayStartUtc),
            deliveredTripsList);

            var alertsByType = FillAlertTypeList(alertByTypeList);

            return new DashboardDto(
                kpis,
                deliveriesPerDay,
                alertsByType
                );


        }

        public async Task<DriverDashboardDto> GetDriverDashboardAsync(int driverId, CancellationToken ct = default)
        {

            var (nowUtc, _, thirtyDaysAgoUtc) = GetUtcDayContext();
            var monthStartUtc = new DateTime(nowUtc.Year, nowUtc.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            var nextMonthStartUtc = monthStartUtc.AddMonths(1);

            var tripsThisMonth = await dashboardRepository.CountTripsPlannedBetweenAsync(monthStartUtc, nextMonthStartUtc, driverId, ct);
            var (deliveredCount, deliveredOnTimeCount) = await dashboardRepository.GetOnTimeRateAsync(driverId, thirtyDaysAgoUtc, ct);
            var alertByTypeList = await dashboardRepository.GetAlertCountsByTypeAsync(thirtyDaysAgoUtc, driverId, ct);

            return new DriverDashboardDto(
                tripsThisMonth,
                CalculateOnTimeRatePercent(deliveredCount, deliveredOnTimeCount),
                FillAlertTypeList(alertByTypeList)
                );

        }

        private static double CalculateOnTimeRatePercent(int deliveredCount, int deliveredOnTimeCount)
        {
            if (deliveredCount <= 0)
                return 0.0;

            return Math.Round((double)deliveredOnTimeCount / deliveredCount * 100, 1);

        }


        private static List<DailyCountDto> FillDailyDeliveryCounts(DateOnly startDate, DateOnly endDate, List<(DateOnly Day, int Count)> list)
        {
            var countsByDay = list.ToDictionary(r => r.Day, r => r.Count);
            var result = new List<DailyCountDto>();

            for (var day = startDate; day <= endDate; day = day.AddDays(1))
                result.Add(new DailyCountDto(day, countsByDay.GetValueOrDefault(day)));

            return result;
        }


        private static List<AlertTypeCountDto> FillAlertTypeList(List<(AlertType Type, int Count)> list)
        {

            var countsByType = list.ToDictionary(r => r.Type, r => r.Count);

            return Enum.GetValues<AlertType>()
                .Select(type => new AlertTypeCountDto(type, countsByType.GetValueOrDefault(type)))
                .ToList();

        }

        private static (DateTime NowUtc, DateTime TodayStartUtc, DateTime ThirtyDaysAgoUtc) GetUtcDayContext() {
            var nowUtc = DateTime.UtcNow;
            var todayStartUtc = DateTime.SpecifyKind(nowUtc.Date, DateTimeKind.Utc);
            return (nowUtc, todayStartUtc, todayStartUtc.AddDays(-30));
        }
    }
}
