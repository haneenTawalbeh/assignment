using System;
using System.Collections.Generic;

namespace TruckTrack.Core.DTOs.Tracking
{
    public record PublicTrackingDto(
        string Reference,
        string Status,
        DateTime ExpectedArrival,
        double? LastLatitude,
        double? LastLongitude,
        DateTime? LastPingTime,
        List<PublicStopDto> Stops
    );
}
