using System.Security.Claims;
using TruckTrack.Core.Exceptions;

namespace TruckTrack.API.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetRequiredUserId(this ClaimsPrincipal user)
        {
            var value = user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("sub")
                ?? user.FindFirstValue("userId");

            if (!int.TryParse(value, out var userId) || userId <= 0)
                throw new UnAuthorizedException(
                    "Invalid or missing user identifier in token.");

            return userId;
        }

    }
}
