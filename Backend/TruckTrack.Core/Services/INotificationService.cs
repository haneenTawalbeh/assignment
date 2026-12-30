
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;

namespace TruckTrack.Core.Services
{
    public interface INotificationService
    {
        Task<List<NotificationDto>> GetByUserIdAsync(int userId, CancellationToken ct = default);

        Task<List<NotificationDto>> GetUnreadByUserIdAsync(int userId, CancellationToken ct = default);

        Task<int> GetUnreadCountByUserIdAsync(int userId, CancellationToken ct = default);

        Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct = default);

        Task MarkAllAsReadAsync(int userId, CancellationToken ct = default);

        Task CreateNotificationAsync(
            int userId,
            string title,
            string message,
            string? link = null,
            CancellationToken ct = default);
    }
}
