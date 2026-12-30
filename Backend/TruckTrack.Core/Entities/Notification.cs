using System;
namespace TruckTrack.Core.Entities{

    public class Notification
    {
        //Primary Key
        public int Id {get; set; }

        //Foreign Key
        public int UserId {get; set;}
        public User? User {get; set;}

        //Notification Information
        public string Title { get; set;} = string.Empty;
        public string Message { get; set;} = string.Empty;
        public string? Link { get; set;}

        //Read Status
        public bool IsRead { get; set;} = false;

        // Creation Date
        public DateTime CreatedAt {get; set;} = DateTime.UtcNow;
    }
}

