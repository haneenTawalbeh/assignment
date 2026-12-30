
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using TruckTrack.API.Hubs;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Services
{
    public class SignalRNotificationSender : IRealtimeNotificationSender
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRNotificationSender(
            IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToUserAsync(
            string userId,
            string title,
            string message,
            string? link = null,
            CancellationToken ct = default)
        {
            await _hubContext.Clients
                .User(userId)
                .SendAsync("ReceiveNotification", new
                {
                    Title = title,
                    Message = message,
                    Link = link
                }, ct);
        }
    }
}