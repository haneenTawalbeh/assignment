using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{
    public record CreateCustomerDto(string Name, string Phone, string Email, bool IsActive=true);

}
