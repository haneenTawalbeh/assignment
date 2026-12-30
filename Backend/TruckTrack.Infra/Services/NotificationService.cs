
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class NotificationService(
        IUnitOfWork unitOfWork,
        IRealtimeNotificationSender realtimeSender) : INotificationService
    {
        public async Task<List<NotificationDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        {
            var notifications = await unitOfWork.Notifications
                .GetByUserIdAsync(userId, ct);

            return notifications.Select(ToDto).ToList();
        }

        public async Task<List<NotificationDto>> GetUnreadByUserIdAsync(int userId, CancellationToken ct = default)
        {
            var notifications = await unitOfWork.Notifications
                .GetUnreadByUserIdAsync(userId, ct);

            return notifications.Select(ToDto).ToList();
        }

        public async Task<int> GetUnreadCountByUserIdAsync(int userId, CancellationToken ct = default)
        {
            return await unitOfWork.Notifications
                .GetUnreadCountByUserIdAsync(userId, ct);
        }

        public async Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default)
        {
            await unitOfWork.Notifications
                .MarkAsReadAsync(notificationId, userId, ct);

            await unitOfWork.CompleteAsync(ct);
        }

        public async Task MarkAllAsReadAsync(int userId, CancellationToken ct = default)
        {
            await unitOfWork.Notifications
                .MarkAllAsReadAsync(userId, ct);

            await unitOfWork.CompleteAsync(ct);
        }

        public async Task CreateNotificationAsync(
            int userId,
            string title,
            string message,
            string? link = null,
            CancellationToken ct = default)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Link = link
            };

            await unitOfWork.Notifications.AddAsync(notification, ct);

            await unitOfWork.CompleteAsync(ct);

            await realtimeSender.SendToUserAsync(
                userId.ToString(),
                title,
                message,
                link,
                ct);
        }

        private static NotificationDto ToDto(Notification n) =>
            new(n.Id, n.Title, n.Message, n.Link, n.IsRead, n.CreatedAt);
    }
}