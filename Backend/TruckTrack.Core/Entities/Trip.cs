
using System;
using System.Collections.Generic;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Trip
    {
        // Primary Key
        public int Id { get; set; }

        // Trip Information
        public string Reference { get; set; } = string.Empty;

        // Foreign Keys 
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public int? TruckId { get; set; }
        public Truck? Truck { get; set; }

        public int? DriverId { get; set; }
        public User? Driver { get; set; }

        // Saved copy of customer details at trip creation
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;

        // Planned and actual trip dates (UTC)
        public DateTime PlannedStart { get; set; }
        public DateTime ExpectedArrival { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

        // Trip Status
        public TripStatus Status { get; set; } = TripStatus.Planned;

        // Random token used for public trip tracking
        public string TrackingToken { get; set; } = string.Empty;

        // Cancellation
        public string? CancelReason { get; set; }

        // A trip can have multiple stops
        public List<TripStop> TripStops { get; set; } = [];

        // A trip can have multiple location pings
        public List<LocationPing> LocationPings { get; set; } = [];

        // A trip can have multiple alerts
        public List<Alert> Alerts { get; set; } = [];

        public DateTime? CompletedAt { get; set; }

    }
}
