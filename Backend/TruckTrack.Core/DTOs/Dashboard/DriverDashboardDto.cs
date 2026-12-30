using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Dashboard
{
    public record DriverDashboardDto(int TripsThisMonth, double OnTimeRate, List<AlertTypeCountDto> AlertsByType);
}
