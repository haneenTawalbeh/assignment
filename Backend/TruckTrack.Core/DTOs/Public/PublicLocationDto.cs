using System;

namespace TruckTrack.Core.DTOs.Public
{
    public record PublicLocationDto(
        double Latitude,
        double Longitude,
        DateTime RecordedAt
    );
}