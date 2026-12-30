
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
    public interface ICustomerRepository : IGenericRepository<Customer>
    {
        Task<Customer?> GetByIdWithZonesAsync(
            int id,
            bool track = false,
            CancellationToken ct = default);

        Task<PagedResultDto<Customer>> GetPagedAsync(
            CustomerQueryParamsDto queryParams,
            CancellationToken ct = default);

        Task<bool> HasTripsAsync(
            int customerId,
            CancellationToken ct = default);
    }
}
