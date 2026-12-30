using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Trips
{
    // Response DTO containing trip stop details (FR-14, FR-20).
    public record TripStopDto(
        int Id,
        int ZoneId,
        string ZoneName,
        ZoneType ZoneType,
        double Latitude,
        double Longitude,
        double RadiusMeters,
        int Sequence,
        DateTime? ArrivedAt,
        string? ReceiverName,
        string? PodPhotoUrl
    );
}
