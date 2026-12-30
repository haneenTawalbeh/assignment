using System;

namespace TruckTrack.Core.DTOs.Tracking
{
    public record LiveTruckUpdateDto(
        int TripId,
        string TripReference,
        int TruckId,
        string PlateNumber,
        string DriverName,
        double Latitude,
        double Longitude,
        double SpeedKmh,
        bool HasOpenAlert,
        DateTime LastUpdated
    );
}