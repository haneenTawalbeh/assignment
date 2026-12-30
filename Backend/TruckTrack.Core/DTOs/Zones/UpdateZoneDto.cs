using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
    public record UpdateZoneDto(string Name, ZoneType Type, double Latitude, double Longitude, double RadiusMeters, int? CustomerId);

}
