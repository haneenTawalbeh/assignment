using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{
    public record CreateTruckDto(string PlateNumber, string Model, decimal CapacityTons, string? PhotoUrl);
}