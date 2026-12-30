using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Audit
{

    public record AuditLogDto(
        int Id,
        int? UserId,
        string Action,
        string EntityName,
        string EntityId,
        string? Details,
        DateTime Timestamp
        );
}
