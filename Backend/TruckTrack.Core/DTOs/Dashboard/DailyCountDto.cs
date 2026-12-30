using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Dashboard
{
    public record DailyCountDto(DateOnly Date, int Count);
}
