
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class AlertRepository(AppDbContext db)
        : GenericRepository<Alert>(db), IAlertRepository
    {
        public async Task<List<Alert>> GetUnacknowledgedAlertsAsync(
            CancellationToken ct = default)
        {
            return await _db.Alerts
                .Include(a => a.Trip)
                .Include(a => a.HandledBy)
                .Where(a => a.Status == AlertStatus.Open)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<Alert>> GetByTripIdAsync(
            int tripId,
            CancellationToken ct = default)
        {
            return await _db.Alerts
                .Include(a => a.Trip)
                .Include(a => a.HandledBy)
                .Where(a => a.TripId == tripId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<Alert?> GetWithDetailsAsync(
            int alertId,
            CancellationToken ct = default)
        {
            return await _db.Alerts
                .Include(a => a.Trip)
                .Include(a => a.HandledBy)
                .FirstOrDefaultAsync(a => a.Id == alertId, ct);
        }

        public async Task<List<Alert>> GetAlertsWithDetailsAsync(
            string? tripReference = null,
            AlertType? type = null,
            AlertStatus? status = null,
            CancellationToken ct = default)
        {
            var query = _db.Alerts
                .AsNoTracking()
                .Include(a => a.Trip)
                .Include(a => a.HandledBy)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(tripReference))
            {
                var pattern = $"%{tripReference.Trim()}%";
                query = query.Where(a =>
                    a.Trip != null &&
                    EF.Functions.ILike(a.Trip.Reference, pattern));
            }

            if (type.HasValue)
            {
                query = query.Where(a => a.Type == type.Value);
            }

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            return await query
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<Alert>> GetByTypeAsync(
            AlertType type,
            CancellationToken ct = default)
        {
            return await _db.Alerts
                .Include(a => a.Trip)
                .Include(a => a.HandledBy)
                .Where(a => a.Type == type)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<bool> HasRecentOpenAlertAsync(
            int tripId,
            AlertType type,
            CancellationToken ct = default)
        {
            var fiveMinutesAgo = DateTime.UtcNow.AddMinutes(-5);

            return await _db.Alerts.AnyAsync(a =>
                a.TripId == tripId &&
                a.Type == type &&
                a.Status == AlertStatus.Open &&
                a.CreatedAt >= fiveMinutesAgo,
                ct);
        }
    }
}
