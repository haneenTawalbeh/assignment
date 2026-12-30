using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Reports
{
    // One row of the trip report (FR-28). Shared by the Excel and PDF exports.
    public record TripReportRowDto(
        string Reference,
        string CustomerName,
        string TruckPlate,
        string DriverName,
        DateTime PlannedStart,
        DateTime ExpectedArrival,
        DateTime? StartedAt,
        DateTime? DeliveredAt,
        double DistanceKm,
        int AlertsCount,
        string Status
    );
}
