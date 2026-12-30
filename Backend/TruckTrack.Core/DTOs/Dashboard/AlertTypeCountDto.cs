using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Dashboard
{
    public record AlertTypeCountDto(AlertType AlertType, int Count);
}
