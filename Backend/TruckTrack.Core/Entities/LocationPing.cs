using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Entities
{
    // Represents a single GPS location ping recorded during an active trip (FR-15, FR-17).
    public class LocationPing
    {
        
        public int Id { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double SpeedKmh { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        // Foreign keys & navigation properties
        public int TripId { get; set; }
        public Trip Trip { get; set; } = null!;
    }
}
