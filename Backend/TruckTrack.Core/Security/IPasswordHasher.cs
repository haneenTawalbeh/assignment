using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Security
{
    public interface IPasswordHasher
    {
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
    }
}
