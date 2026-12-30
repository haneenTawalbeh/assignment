using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;


namespace TruckTrack.Core.DTOs
{
    public record TruckDto(int Id, string PlateNumber, string Model, decimal CapacityTons, TruckStatus Status, string? PhotoUrl);

}
