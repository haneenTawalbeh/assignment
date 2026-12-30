using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Zone
    {
        public int Id { get; set; }

        public int? CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public string Name { get; set; } = string.Empty;
        public ZoneType Type { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double RadiusMeters { get; set; }

        public List<TripStop> TripStops { get; set; } = [];


    }
}
