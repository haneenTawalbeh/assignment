
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;

namespace TruckTrack.Core.Repositories
{
    public interface ITruckRepository : IGenericRepository<Truck>
    {
        Task<PagedResultDto<Truck>> GetPagedAsync(
            TruckQueryParamsDto queryParams,
            CancellationToken ct = default);

        Task<bool> PlateNumberExistsAsync(
            string plateNumber,
            int? excludeTruckId = null,
            CancellationToken ct = default);

        Task<List<Truck>> GetAvailableAsync(
            CancellationToken ct = default);
    }
}
