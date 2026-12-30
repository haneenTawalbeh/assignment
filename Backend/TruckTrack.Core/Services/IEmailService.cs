using System.Threading;
using System.Threading.Tasks;

namespace TruckTrack.Core.Services
{
    public interface IEmailService
    {
        // Sends an email to the customer when the trip starts.
        Task SendTripStartedEmailAsync(
            string customerEmail,
            string customerName,
            string tripReference,
            string trackingToken,
            CancellationToken ct = default);

        // Sends an email to the customer when the trip is delivered.
        Task SendTripDeliveredEmailAsync(
            string customerEmail,
            string customerName,
            string tripReference,
            CancellationToken ct = default);

        // Sends a password reset email containing a single-use reset link.
        Task SendPasswordResetEmailAsync(
            string toEmail,
            string userName,
            string resetLink,
            int expiryMinutes,
            CancellationToken ct = default);
    }
}