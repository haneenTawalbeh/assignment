
using System.Threading;
using System.Threading.Tasks;

namespace TruckTrack.Core.Services
{
    public interface IRealtimeNotificationSender
    {
        Task SendToUserAsync(
            string userId,
            string title,
            string message,
            string? link = null,
            CancellationToken ct = default);
    }
}
