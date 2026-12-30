
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class NotificationRepository(AppDbContext db)
        : GenericRepository<Notification>(db), INotificationRepository
    {
        public async Task<List<Notification>> GetUnreadByUserIdAsync(
            int userId,
            CancellationToken ct = default)
        {
            return await _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<Notification>> GetByUserIdAsync(
            int userId,
            CancellationToken ct = default)
        {
            return await _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task MarkAllAsReadAsync(
            int userId,
            CancellationToken ct = default)
        {
            var notifications = await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync(ct);

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }
        }

        public async Task<int> GetUnreadCountByUserIdAsync(
            int userId,
            CancellationToken ct = default)
        {
            return await _db.Notifications
                .AsNoTracking()
                .CountAsync(
                    n => n.UserId == userId && !n.IsRead,
                    ct);
        }

        public async Task MarkAsReadAsync(
            int notificationId,
            int userId,
            CancellationToken ct = default)
        {
            var notification = await _db.Notifications
                .FirstOrDefaultAsync(
                    n => n.Id == notificationId && n.UserId == userId,
                    ct);

            if (notification != null)
            {
                notification.IsRead = true;
            }
        }
    }
}