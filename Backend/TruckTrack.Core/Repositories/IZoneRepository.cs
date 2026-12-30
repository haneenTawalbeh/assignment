using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;

namespace TruckTrack.Core.Repositories
{
    public interface IZoneRepository : IGenericRepository<Zone>
    {
        Task<PagedResultDto<Zone>> GetPagedAsync(ZoneQueryParamsDto queryParams, CancellationToken ct = default);

        Task<List<Zone>> GetRestrictedZonesAsync(CancellationToken ct = default);
        Task<List<Zone>> GetWarehouseZonesAsync(CancellationToken ct = default);

        Task<List<Zone>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default);
        Task<bool> IsZoneInUseByTripsAsync(int zoneId, CancellationToken ct = default);
    }
}