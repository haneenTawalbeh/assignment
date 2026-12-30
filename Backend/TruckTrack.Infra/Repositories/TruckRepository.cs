
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class TruckRepository(AppDbContext db) : GenericRepository<Truck>(db), ITruckRepository
    {


        public async Task<PagedResultDto<Truck>> GetPagedAsync(TruckQueryParamsDto queryParams, CancellationToken ct = default)
        {
            var page = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
            var pageSize = queryParams.PageSize < 1 ? 10 : Math.Clamp(queryParams.PageSize, 1, 50);

            var trucks = _db.Trucks.AsNoTracking();

            if (queryParams.Status.HasValue)
            {
                trucks = trucks.Where(t => t.Status == queryParams.Status.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var pattern = $"%{queryParams.Search.Trim()}%";
                trucks = trucks.Where(t =>
                    EF.Functions.ILike(t.PlateNumber, pattern) ||
                    EF.Functions.ILike(t.Model, pattern));
            }

            var totalCount = await trucks.CountAsync(ct);

            trucks = (queryParams.SortBy?.ToLower(), queryParams.SortDescending) switch
            {
                ("model", true) => trucks.OrderByDescending(t => t.Model).ThenBy(t => t.Id),
                ("model", false) => trucks.OrderBy(t => t.Model).ThenBy(t => t.Id),
                ("capacitytons", true) => trucks.OrderByDescending(t => t.CapacityTons).ThenBy(t => t.Id),
                ("capacitytons", false) => trucks.OrderBy(t => t.CapacityTons).ThenBy(t => t.Id),
                ("status", true) => trucks.OrderByDescending(t => t.Status).ThenBy(t => t.Id),
                ("status", false) => trucks.OrderBy(t => t.Status).ThenBy(t => t.Id),
                (_, true) => trucks.OrderByDescending(t => t.PlateNumber).ThenBy(t => t.Id),
                _ => trucks.OrderBy(t => t.PlateNumber).ThenBy(t => t.Id)
            };



            var items = await trucks
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResultDto<Truck>(items, totalCount, page, pageSize);


        }

        public async Task<bool> PlateNumberExistsAsync(string plateNumber, int? excludeTruckId = null, CancellationToken ct = default)
        {
            var trimmed = plateNumber.Trim().ToUpperInvariant();

            return await _db.Trucks.AsNoTracking()
                .AnyAsync(t => t.PlateNumber == trimmed &&
                    (!excludeTruckId.HasValue || t.Id != excludeTruckId.Value), ct);
        }

        public async Task<List<Truck>> GetAvailableAsync(CancellationToken ct = default){
            return await _db.Trucks.AsNoTracking().Where(t => t.Status == TruckStatus.Available &&
            !_db.Trips.Any(tr => tr.TruckId == t.Id && (tr.Status == TripStatus.Dispatched || tr.Status == TripStatus.InTransit)))
                .OrderBy(t => t.PlateNumber).ThenBy(t => t.Id).ToListAsync(ct);

        }




    }
}