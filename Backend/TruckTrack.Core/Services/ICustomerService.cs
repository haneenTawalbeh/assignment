using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;

namespace TruckTrack.Core.Services
{
    public interface ICustomerService
    {
        Task<PagedResultDto<CustomerDto>> GetCustomersAsync(CustomerQueryParamsDto queryParams, CancellationToken ct = default);

        Task<CustomerDetailsDto> GetCustomerByIdAsync(int id, CancellationToken ct = default);

        Task<CustomerDetailsDto> CreateCustomerAsync(CreateCustomerDto dto, int? actorUserId = null, CancellationToken ct = default);

        Task<CustomerDetailsDto> UpdateCustomerAsync(int id, UpdateCustomerDto dto, int? actorUserId = null, CancellationToken ct = default);

        Task DeleteCustomerAsync(int id, int? actorUserId = null, CancellationToken ct = default);

        Task<CustomerDetailsDto> DeactivateCustomerAsync(int id, int? actorUserId = null, CancellationToken ct = default);
    }
}