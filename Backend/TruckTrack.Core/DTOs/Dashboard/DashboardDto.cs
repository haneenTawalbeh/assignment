using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Dashboard
{
    public record DashboardDto(DashboardKpiDto Kpis,List<DailyCountDto> TripsCompletedPerDay, List<AlertTypeCountDto> AlertsByType);
}
