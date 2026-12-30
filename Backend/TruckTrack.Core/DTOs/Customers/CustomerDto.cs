using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{
    public record CustomerDto(int Id, string Name, string Phone, string Email, bool IsActive);

}
