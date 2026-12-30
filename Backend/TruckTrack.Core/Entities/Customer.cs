using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Entities
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;


        public List<Zone> Zones { get; set; } = [];
        public List<Trip> Trips { get; set; } = [];

    }
}
