using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Dashboard
{
    public record DashboardKpiDto
    (
        int TrucksOnTheRoad,
        int TripsToday,
        double OnTimeRate,
        int OpenAlerts
    );
}
