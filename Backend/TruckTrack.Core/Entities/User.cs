namespace TruckTrack.Core.Entities
{
    // Represents a system user (Admin, Dispatcher, or Driver).
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? PhotoUrl { get; set; }


        // Driver-specific license details (FR-05)
        public string? LicenceNumber { get; set; }
        public DateTime? LicenceExpiry { get; set; }


        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


        // Foreign key & navigation properties
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;
        public List<Trip> Trips { get; set; } = [];
        public List<Notification> Notifications { get; set; } = [];
    }
}
