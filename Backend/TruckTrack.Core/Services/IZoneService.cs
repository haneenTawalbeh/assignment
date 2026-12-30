using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Services
{
    public interface IZoneService
    {
        Task<PagedResultDto<ZoneDto>> GetZonesAsync(ZoneQueryParamsDto queryParams, CancellationToken ct = default);

        Task<ZoneDto> GetByIdAsync(int id, CancellationToken ct = default);

        Task<List<ZoneDto>> GetByTypeAsync(ZoneType type, CancellationToken ct = default);

        Task<List<ZoneDto>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default);

        Task<ZoneDto> CreateAsync(CreateZoneDto dto, int? actorUserId = null, CancellationToken ct = default);

        Task<ZoneDto> UpdateAsync(int id, UpdateZoneDto dto, int? actorUserId = null, CancellationToken ct = default);

        Task DeleteAsync(int id, int? actorUserId = null, CancellationToken ct = default);

        bool IsPointInsideZone(double latitude, double longitude, double zoneLat, double zoneLon, double radiusMeters);
    }
}