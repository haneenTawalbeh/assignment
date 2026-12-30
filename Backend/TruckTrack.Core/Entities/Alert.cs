using System;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities{

    public class Alert
    {
        //Primary Key
        public int Id { get; set; }

        //Foreign Key
        public int TripId { get; set; }
        public Trip? Trip { get; set; }

        //Alert information
        public AlertType Type { get; set; }
        public string Message { get; set; } = string.Empty;

        public double Latitude { get; set; }
        public double Longitude { get; set; }

        //Alert status
        public AlertStatus Status { get; set; } = AlertStatus.Open;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Employee handled the alert
        public int? HandledById { get; set; }
        public User? HandledBy { get; set; }

        //Resolution
        public string? ResolutionNote { get; set; }
    }
}
