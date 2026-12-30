using System;
using System.Collections.Generic;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Public
{
    public record PublicTripTrackingDto(
        TripStatus Status,
        List<PublicTripStopDto> Stops,
        PublicLocationDto? LastPosition,
        DateTime? ExpectedArrival
    );
}