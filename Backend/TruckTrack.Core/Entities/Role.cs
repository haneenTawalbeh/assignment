using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class Role
    {
        //Represents a system role assigned to users (Admin, Dispatcher, Driver).
        public int Id { get; set; }
        public RoleType Name { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        //Navigation property
        public List<User> Users { get; set; } = [];

    }
}
