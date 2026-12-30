
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Repositories
{
    public interface IAlertRepository : IGenericRepository<Alert>
    {
        Task<List<Alert>> GetUnacknowledgedAlertsAsync(
            CancellationToken ct = default);

        Task<List<Alert>> GetByTripIdAsync(
            int tripId,
            CancellationToken ct = default);

        Task<List<Alert>> GetByTypeAsync(
            AlertType type,
            CancellationToken ct = default);

        Task<Alert?> GetWithDetailsAsync(
            int alertId,
            CancellationToken ct = default);

        Task<List<Alert>> GetAlertsWithDetailsAsync(
            string? tripReference = null,
            AlertType? type = null,
            AlertStatus? status = null,
            CancellationToken ct = default);

        Task<bool> HasRecentOpenAlertAsync(
            int tripId,
            AlertType type,
            CancellationToken ct = default);
    }
}
