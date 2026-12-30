using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs.Audit;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class AuditRepository(AppDbContext db) : GenericRepository<AuditLog>(db), IAuditRepository
    {
        public async Task<PagedResultDto<AuditLogDto>> GetPagedAsync(
        AuditLogQueryDto query,
        CancellationToken ct = default)
        {
            var page = Math.Max(query.Page, 1);
            var pageSize = Math.Clamp(query.PageSize, 1, 50);

            IQueryable<AuditLog> q = _db.AuditLogs.AsNoTracking();

            if (query.UserId.HasValue)
                q = q.Where(x => x.UserId == query.UserId.Value);


            if (!string.IsNullOrWhiteSpace(query.Action)) {
                var action = query.Action.Trim();
                q = q.Where(a => a.Action == action);
            }

            if (!string.IsNullOrWhiteSpace(query.EntityName))
            {
                var entityName = query.EntityName.Trim();
                q = q.Where(x => x.EntityName == entityName);
            }

            if (query.From.HasValue)

                q = q.Where(x => x.Timestamp >= query.From.Value);

            if (query.To.HasValue)
                q = q.Where(x => x.Timestamp <= query.To.Value);

            var totalCount = await q.CountAsync(ct);

            var items = await q.OrderByDescending(a => a.Timestamp)
                .ThenByDescending(a => a.Id)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(a => new AuditLogDto(
                        a.Id,
                        a.UserId,
                        a.Action,
                        a.EntityName,
                        a.EntityId,
                        a.Details,
                        a.Timestamp
                    )).ToListAsync(ct);

            return new PagedResultDto<AuditLogDto>(items, totalCount, page, pageSize);


        }


    }
}
