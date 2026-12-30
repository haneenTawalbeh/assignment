using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Trips
{
    // Response DTO containing alert details associated with a trip (FR-14).
    public record TripAlertDto(
        int Id,
        AlertType Type,
        string Message,
        double Latitude,
        double Longitude,
        AlertStatus Status,
        DateTime CreatedAt,
        string? ResolutionNote
    );
}
