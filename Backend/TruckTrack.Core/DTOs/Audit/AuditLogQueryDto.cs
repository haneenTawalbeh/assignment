using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs.Audit
{
    public record AuditLogQueryDto
    {
        public int? UserId { get; init; }
        public string? Action { get; init; }
        public string? EntityName { get; init; }
        public DateTime? From { get; init; }
        public DateTime? To { get; init; }
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 50;
    }
}
