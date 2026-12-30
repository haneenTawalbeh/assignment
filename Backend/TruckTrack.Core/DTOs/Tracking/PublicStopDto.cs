using System;

namespace TruckTrack.Core.DTOs.Tracking
{
    public record PublicStopDto(
        int Sequence,
        string ZoneName,
        DateTime? ArrivedAt
    );
}