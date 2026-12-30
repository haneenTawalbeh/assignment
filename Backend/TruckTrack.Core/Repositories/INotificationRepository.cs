
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface INotificationRepository : IGenericRepository<Notification>
    {
        Task<List<Notification>> GetUnreadByUserIdAsync(
            int userId,
            CancellationToken ct = default);

        Task<List<Notification>> GetByUserIdAsync(
            int userId,
            CancellationToken ct = default);

        Task<int> GetUnreadCountByUserIdAsync(
            int userId,
            CancellationToken ct = default);

        Task MarkAsReadAsync(
            int notificationId,
            int userId,
            CancellationToken ct = default);

        Task MarkAllAsReadAsync(
            int userId,
            CancellationToken ct = default);
    }
}