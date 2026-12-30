using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Infra.Data;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;


namespace TruckTrack.Infra.Repositories
{
    public class ZoneRepository(AppDbContext db): GenericRepository<Zone>(db), IZoneRepository
    {

        public async Task<PagedResultDto<Zone>> GetPagedAsync(ZoneQueryParamsDto queryParams, CancellationToken ct = default)
        {
            var page = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
            var pageSize = queryParams.PageSize < 1 ? 10 : Math.Clamp(queryParams.PageSize, 1, 50);

            var zones = _db.Zones.AsNoTracking()
                .Include(z => z.Customer).AsQueryable();

            if (queryParams.Type.HasValue)
            {
                zones = zones.Where(z => z.Type == queryParams.Type.Value);
            }

            if (queryParams.CustomerId.HasValue)
            {
                zones = zones.Where(z => z.CustomerId == queryParams.CustomerId.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var pattern = $"%{queryParams.Search.Trim()}%";
                zones = zones.Where(z =>
                    EF.Functions.ILike(z.Name, pattern) ||
                    (z.Customer != null && EF.Functions.ILike(z.Customer.Name, pattern)));
            }


            var totalCount = await zones.CountAsync(ct);

            zones = (queryParams.SortBy?.ToLower(), queryParams.SortDescending) switch
            {

                ("type", true) => zones.OrderByDescending(z => z.Type).ThenBy(z => z.Id),
                ("type", false) => zones.OrderBy(z => z.Type).ThenBy(z => z.Id),
                ("customer", true) => zones.OrderByDescending(z => z.Customer != null ? z.Customer.Name : string.Empty).ThenBy(z => z.Id),
                ("customer", false) => zones.OrderBy(z => z.Customer != null ? z.Customer.Name : string.Empty).ThenBy(z => z.Id),
                (_, true) => zones.OrderByDescending(z => z.Name).ThenBy(z => z.Id),
                _ => zones.OrderBy(z => z.Name).ThenBy(z => z.Id)
            };


            var items = await zones
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResultDto<Zone>(items, totalCount, page, pageSize);




        }

        public async Task<List<Zone>> GetRestrictedZonesAsync(CancellationToken ct = default) { 
                return await _db.Zones.AsNoTracking()
                .Where(z => z.Type == ZoneType.Restricted)
                .OrderBy(z => z.Name)
                .ToListAsync(ct);

        }

        public async Task<List<Zone>> GetWarehouseZonesAsync(CancellationToken ct = default)
        {
            return await _db.Zones.AsNoTracking()
            .Where(z => z.Type == ZoneType.Warehouse)
            .OrderBy(z => z.Name)
            .ToListAsync(ct);

        }


        public async Task<List<Zone>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default) {
            return await _db.Zones
                .AsNoTracking()
                .Where(z => z.CustomerId == customerId)
                .OrderBy(z => z.Name)
                .ToListAsync(ct);
        }

        public async Task<bool> IsZoneInUseByTripsAsync(int zoneId, CancellationToken ct = default)
        {
            return await _db.TripStops.AsNoTracking()
                .AnyAsync(ts => ts.ZoneId == zoneId, ct);

        }


    }
}