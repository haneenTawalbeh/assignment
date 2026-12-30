namespace TruckTrack.Core.DTOs.Trips;

public record TripReplayPointDto(
    double Latitude,
    double Longitude,
    DateTime RecordedAt,
    double SpeedKmh
);

public record TripReplayAlertDto(
    int Id,
    string Type,
    string Message,
    double Latitude,
    double Longitude,
    DateTime CreatedAt
);

public record TripReplayResponseDto(
    int TripId,
    int IntervalSeconds,
    int Count,
    IReadOnlyList<TripReplayPointDto> Points,
    IReadOnlyList<TripReplayAlertDto> Alerts
);