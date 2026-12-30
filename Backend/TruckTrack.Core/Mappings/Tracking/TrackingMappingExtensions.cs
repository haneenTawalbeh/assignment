using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Tracking;

// Maps LocationPingRequestDto -> LocationPing, LocationPing -> LocationPingResponseDto,
// and active Trip + latest LocationPing -> LiveTruckUpdateDto (FR-16, FR-17, FR-18).
public static class TrackingMappingExtensions
{
    public static LocationPing ToEntity(this LocationPingRequestDto dto)
    {
        return new LocationPing
        {
            TripId = dto.TripId,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SpeedKmh = dto.SpeedKmh,
            RecordedAt = DateTime.UtcNow
        };
    }

    public static LocationPingResponseDto ToResponseDto(this LocationPing ping)
    {
        return new LocationPingResponseDto(
            TripId: ping.TripId,
            Latitude: ping.Latitude,
            Longitude: ping.Longitude,
            SpeedKmh: ping.SpeedKmh,
            RecordedAt: ping.RecordedAt
        );
    }

    public static LiveTruckUpdateDto ToLiveTruckUpdateDto(this Trip trip, LocationPing lastPing, bool hasOpenAlert)
    {
        return new LiveTruckUpdateDto(
            TripId: trip.Id,
            TripReference: trip.Reference,
            TruckId: trip.TruckId ?? 0,
            PlateNumber: trip.Truck?.PlateNumber ?? string.Empty,
            DriverName: trip.Driver?.FullName ?? string.Empty,
            Latitude: lastPing.Latitude,
            Longitude: lastPing.Longitude,
            SpeedKmh: lastPing.SpeedKmh,
            HasOpenAlert: hasOpenAlert,
            LastUpdated: lastPing.RecordedAt
        );
    }
}