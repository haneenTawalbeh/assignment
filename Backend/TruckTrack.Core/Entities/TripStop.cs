using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Entities
{
    public class TripStop
    {
        // Primary Key
        public int Id { get; set; }

        // Foreign Keys
        public int TripId { get; set; }
        public Trip? Trip { get; set; }

        public int ZoneId { get; set; }
        public Zone? Zone { get; set; }

        // Stop Information
        public int Sequence { get; set; }

        // Arrival Information
        public DateTime? ArrivedAt { get; set; }

        // Proof of Delivery
        public string? ReceiverName { get; set; }
        public string? PodPhotoUrl { get; set; }
    
    }
}
