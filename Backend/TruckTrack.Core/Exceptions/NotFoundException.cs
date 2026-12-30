using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }

        public NotFoundException(string entityName, object key)
            : base($"{entityName} with key ({key}) was not found.") { }
    }
}
