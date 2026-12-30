
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Services
{
    public interface IAlertService
    {
        Task<AlertResponseDto?> CheckSpeedAsync(LocationPing ping, CancellationToken ct = default);

        Task<AlertResponseDto?> CheckRestrictedZoneAsync(LocationPing ping, CancellationToken ct = default);

        Task<List<AlertResponseDto>> GetAlertsAsync(
            string? tripReference = null,
            AlertType? type = null,
            AlertStatus? status = null,
            CancellationToken ct = default);

        Task<AlertResponseDto> AcknowledgeAlertAsync(
            int alertId,
            int handledById,
            CancellationToken ct = default);

        Task<AlertResponseDto> ResolveAlertAsync(
            int alertId,
            int handledById,
            string resolutionNote,
            CancellationToken ct = default);
    }
}