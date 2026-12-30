using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
    public record UpdateTruckDto(string PlateNumber, string Model, decimal CapacityTons, 
        TruckStatus? Status, string? PhotoUrl);

}
