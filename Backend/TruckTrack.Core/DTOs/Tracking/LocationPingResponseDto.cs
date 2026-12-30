using System;

namespace TruckTrack.Core.DTOs.Tracking
{
    public record LocationPingResponseDto(
        int TripId,
        double Latitude,
        double Longitude,
        double SpeedKmh,
        DateTime? RecordedAt
    );
}