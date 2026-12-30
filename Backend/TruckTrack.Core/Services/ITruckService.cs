using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Services;

public interface ITruckService
{
    Task<PagedResultDto<TruckDto>> GetPagedAsync(TruckQueryParamsDto queryParams, CancellationToken ct = default);
    Task<TruckDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<TruckDto>> GetAvailableAsync(CancellationToken ct = default);
    Task<TruckDto> CreateAsync(CreateTruckDto dto, CancellationToken ct = default);
    Task<TruckDto> UpdateAsync(int id, UpdateTruckDto dto, CancellationToken ct = default);
    Task<TruckDto> UpdatePhotoAsync(int id, string? photoUrl, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

    Task<TruckDto> UpdateStatusAsync(int id, CancellationToken ct = default);

}