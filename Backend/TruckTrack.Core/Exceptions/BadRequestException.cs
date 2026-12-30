using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Exceptions
{
    public class BadRequestException(string message) : Exception(message)
    {
    }
}
