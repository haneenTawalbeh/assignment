using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Audit;
using TruckTrack.Core.DTOs.Common;

namespace TruckTrack.Core.Services
{
    public interface IAuditService
    {
        Task RecordAsync(
        int? userId,
        string action,
        string entityName,
        string entityId,
        string? details = null,
        CancellationToken ct = default);

        Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(
        AuditLogQueryDto query,
        CancellationToken ct = default);
    }
}
