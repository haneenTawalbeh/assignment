using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Truck
    {
        public int Id { get; set; }
        public string PlateNumber { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public decimal CapacityTons { get; set; }
        public TruckStatus Status { get; set; } = TruckStatus.Available;

        public  string? PhotoUrl { get; set;}

        public List<Trip> Trips { get; set; } = [];

    }
}
