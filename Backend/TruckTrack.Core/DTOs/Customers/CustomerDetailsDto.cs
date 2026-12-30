using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{
    public record CustomerDetailsDto(int Id, string Name, string Phone, string Email, bool IsActive, List<ZoneDto> Zones);

}
