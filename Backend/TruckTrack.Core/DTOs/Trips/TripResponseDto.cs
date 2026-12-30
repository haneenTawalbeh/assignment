using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Enums;


namespace TruckTrack.Core.DTOs.Trips
{
    // Response DTO containing complete trip details, including stops, route, and alerts (FR-14).
    public record TripResponseDto(
        int Id,
        string Reference,
        int CustomerId,
        int? TruckId,
        string? TruckModel,
        int? DriverId,
        string CustomerName,
        string CustomerPhone,
        string CustomerEmail,
        DateTime PlannedStart,
        DateTime ExpectedArrival,
        DateTime? StartedAt,
        DateTime? DeliveredAt,
        TripStatus Status,
        string? CancelReason,
        string TrackingToken,
        List<TripStopDto> Stops,
        List<LocationPingResponseDto> Route,
        List<TripAlertDto> Alerts
    );
}
