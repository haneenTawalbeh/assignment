using DocumentFormat.OpenXml.Spreadsheet;
using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Mappings.Zones;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services;

public class ZoneService(
    IUnitOfWork unitOfWork,
    IValidator<CreateZoneDto> createValidator,
    IValidator<UpdateZoneDto> updateValidator,
    IAuditService auditService) : IZoneService
{
    public async Task<PagedResultDto<ZoneDto>> GetZonesAsync(ZoneQueryParamsDto queryParams, CancellationToken ct = default)
    {
        var pagedZones = await unitOfWork.Zones.GetPagedAsync(queryParams, ct);

        var items = pagedZones.Items
            .Select(z => z.ToZoneDto())
            .ToList();

        return new PagedResultDto<ZoneDto>(
            items,
            pagedZones.TotalCount,
            pagedZones.PageNumber,
            pagedZones.PageSize);
    }

    public async Task<ZoneDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Zone with ID {id} was not found.");

        string? customerName = null;
        if (zone.CustomerId.HasValue)
        {
            var customer = await unitOfWork.Customers.GetByIdAsync(zone.CustomerId.Value, ct);
            customerName = customer?.Name;
        }

        return zone.ToZoneDto(customerName);
    }

    public async Task<List<ZoneDto>> GetByTypeAsync(ZoneType type, CancellationToken ct = default)
    {
        var zones = type switch
        {
            ZoneType.Restricted => await unitOfWork.Zones.GetRestrictedZonesAsync(ct),
            ZoneType.Warehouse => await unitOfWork.Zones.GetWarehouseZonesAsync(ct),
            _ => (await unitOfWork.Zones.GetAllAsync(ct)).Where(z => z.Type == type).ToList()
        };

        return zones.Select(z => z.ToZoneDto()).ToList();
    }

    public async Task<List<ZoneDto>> GetByCustomerIdAsync(int customerId, CancellationToken ct = default)
    {
        _ = await unitOfWork.Customers.GetByIdAsync(customerId, ct)
            ?? throw new NotFoundException($"Customer with ID {customerId} was not found.");

        var zones = await unitOfWork.Zones.GetByCustomerIdAsync(customerId, ct);
        return zones.Select(z => z.ToZoneDto()).ToList();
    }

    public async Task<ZoneDto> CreateAsync(CreateZoneDto dto, int? actorUserId = null, CancellationToken ct = default)
    {
        await createValidator.ValidateAndThrowAsync(dto, ct);

        var (customerId, customerName) = await ValidateAndNormalizeCustomerAsync(dto.Type, dto.CustomerId, ct);

        var zone = dto.ToEntity();
        zone.CustomerId = customerId;

        await unitOfWork.Zones.AddAsync(zone, ct);
        await unitOfWork.CompleteAsync(ct);

        await auditService.RecordAsync(
            userId: actorUserId,
            action: AuditAction.ZoneCreated.ToString(),
            entityName: AuditEntity.Zone.ToString(),
            entityId: zone.Id.ToString(),
            details: $"Name={zone.Name}, Type={zone.Type}");

        return zone.ToZoneDto(customerName);
    }

    public async Task<ZoneDto> UpdateAsync(int id, UpdateZoneDto dto, int? actorUserId = null, CancellationToken ct = default)
    {
        await updateValidator.ValidateAndThrowAsync(dto, ct);

        var zone = await unitOfWork.Zones.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Zone with ID {id} was not found.");

        var (customerId, customerName) = await ValidateAndNormalizeCustomerAsync(dto.Type, dto.CustomerId, ct);

        if (dto.Type != zone.Type || customerId != zone.CustomerId)
        {
            var inUse = await unitOfWork.Zones.IsZoneInUseByTripsAsync(id, ct);
            if (inUse)
            {
                throw new ConflictException(
                    "Cannot change Type or CustomerId of a zone that is already used in trips.");
            }
        }

        zone.ApplyUpdate(dto);
        zone.CustomerId = customerId;

        unitOfWork.Zones.Update(zone);
        await unitOfWork.CompleteAsync(ct);

        await auditService.RecordAsync(
            userId: actorUserId,
            action: AuditAction.ZoneUpdated.ToString(),
            entityName: AuditEntity.Zone.ToString(),
            entityId: zone.Id.ToString(),
            details: $"Name={zone.Name}, Type={zone.Type}");

        return zone.ToZoneDto(customerName);
    }

    public async Task DeleteAsync(int id, int? actorUserId = null, CancellationToken ct = default)
    {
        var zone = await unitOfWork.Zones.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Zone with ID {id} was not found.");

        var inUse = await unitOfWork.Zones.IsZoneInUseByTripsAsync(id, ct);
        if (inUse)
        {
            throw new ConflictException("Cannot delete a zone that is referenced by trips.");
        }

        unitOfWork.Zones.Delete(zone);
        await unitOfWork.CompleteAsync(ct);

        await auditService.RecordAsync(
            userId: actorUserId,
            action: AuditAction.ZoneDeleted.ToString(),
            entityName: AuditEntity.Zone.ToString(),
            entityId: id.ToString(),
            details: $"Name={zone.Name}, Type={zone.Type}");
    }

    public bool IsPointInsideZone(
        double latitude,
        double longitude,
        double zoneLat,
        double zoneLon,
        double radiusMeters)
    {
        return GeoHelper.IsWithinRadius(
            latitude, longitude,
            zoneLat, zoneLon,
            radiusMeters);
    }

    private async Task<(int? CustomerId, string? CustomerName)> ValidateAndNormalizeCustomerAsync(
        ZoneType type,
        int? customerId,
        CancellationToken ct = default)
    {
        if (type == ZoneType.Delivery)
        {
            if (!customerId.HasValue || customerId.Value <= 0)
            {
                throw new BadRequestException("CustomerId is required for Delivery zones.");
            }

            var customer = await unitOfWork.Customers.GetByIdAsync(customerId.Value, ct)
                ?? throw new NotFoundException($"Customer with ID {customerId.Value} was not found.");

            return (customer.Id, customer.Name);
        }

        if (customerId.HasValue)
        {
            throw new BadRequestException($"CustomerId must be empty for {type} zones.");
        }

        return (null, null);
    }
}