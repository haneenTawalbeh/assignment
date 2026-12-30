using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Tracking
{
    public record LocationPingRequestDto(
        int TripId,
        double Latitude,
        double Longitude,
        double SpeedKmh
        );
}
