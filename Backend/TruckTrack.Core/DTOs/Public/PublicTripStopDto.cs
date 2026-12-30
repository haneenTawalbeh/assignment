namespace TruckTrack.Core.DTOs.Public
{
    public record PublicTripStopDto(
        int Sequence,
        string ZoneName,
        double Latitude,
        double Longitude,
        DateTime? ArrivedAt
    );
}