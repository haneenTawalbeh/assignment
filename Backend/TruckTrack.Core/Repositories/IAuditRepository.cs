using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Audit;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface IAuditRepository:IGenericRepository<AuditLog>
    {

        Task<PagedResultDto<AuditLogDto>> GetPagedAsync(AuditLogQueryDto query,CancellationToken ct = default);

    }
}
