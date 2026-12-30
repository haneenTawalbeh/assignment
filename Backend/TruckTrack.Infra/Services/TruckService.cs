using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Mappings.Trucks;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services;

public class TruckService(IUnitOfWork unitOfWork,
    IValidator<CreateTruckDto> createTruckValidator,
    IValidator<UpdateTruckDto> updateTruckValidator) : ITruckService
{
    //Retrieve a paginated list of trucks based on query parameters.
    public async Task<PagedResultDto<TruckDto>> GetPagedAsync(TruckQueryParamsDto queryParams, CancellationToken ct = default) { 

        var allTrucks = await unitOfWork.Trucks.GetPagedAsync(queryParams, ct);

        var items = allTrucks.Items.Select(t=>t.ToTruckDto()).ToList();

        return new PagedResultDto<TruckDto>(items,
            allTrucks.TotalCount,
            allTrucks.PageNumber,
            allTrucks.PageSize);

    }


    // Retrieve a truck by its ID.
    public async Task<TruckDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var truck = await unitOfWork.Trucks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Truck with ID '{id}' was not found.");

        return truck.ToTruckDto();
    }


    // Retrieve a list of available trucks.
    public async Task<List<TruckDto>> GetAvailableAsync(CancellationToken ct = default)
    {
        var trucks = await unitOfWork.Trucks.GetAvailableAsync(ct);
        return trucks.Select(t => t.ToTruckDto()).ToList();

    }


    public async Task<TruckDto> CreateAsync(CreateTruckDto dto, CancellationToken ct = default)
    {
        await createTruckValidator.ValidateAndThrowAsync(dto, ct);


        if (await unitOfWork.Trucks.PlateNumberExistsAsync(dto.PlateNumber, ct: ct))
        {
            throw new ConflictException($"A truck with plate number '{dto.PlateNumber}' already exists.");
        }

        var truck = dto.ToEntity();

        await unitOfWork.Trucks.AddAsync(truck, ct);
        await unitOfWork.CompleteAsync(ct);

        return truck.ToTruckDto();
    }

    public async Task<TruckDto> UpdateAsync(int id, UpdateTruckDto dto, CancellationToken ct = default)
    {
        await updateTruckValidator.ValidateAndThrowAsync(dto, ct);

        var truck = await unitOfWork.Trucks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Truck with ID '{id}' was not found.");



        if (await unitOfWork.Trucks.PlateNumberExistsAsync(dto.PlateNumber, excludeTruckId: id, ct: ct))
        {
            throw new ConflictException($"A truck with plate number '{dto.PlateNumber}' already exists.");
        }

        if (dto.Status!.Value != truck.Status)
            await ValidateManualStatusTransition(id, truck.Status, dto.Status.Value, ct);



        truck.ApplyUpdate(dto);

        unitOfWork.Trucks.Update(truck);
        await unitOfWork.CompleteAsync(ct);

        return truck.ToTruckDto();
    }

    public async Task<TruckDto> UpdatePhotoAsync(
    int id,
    string? photoUrl,
    CancellationToken ct = default)
    {
        var truck = await unitOfWork.Trucks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Truck with ID '{id}' was not found.");

        truck.PhotoUrl = photoUrl;

        await unitOfWork.CompleteAsync(ct);

        return truck.ToTruckDto();
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var truck = await unitOfWork.Trucks.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Truck with ID '{id}' was not found.");


        if (await unitOfWork.Trips.TruckHasTripsAsync(id, ct))
        {
            throw new ConflictException(
                $"Cannot delete truck '{truck.PlateNumber}' because it is referenced by existing trips.");
        }

        unitOfWork.Trucks.Delete(truck);
        await unitOfWork.CompleteAsync(ct);
    }



    private async Task ValidateManualStatusTransition(int truckId,TruckStatus currentStatus, TruckStatus newStatus, CancellationToken ct = default)
    {


if (await unitOfWork.Trips.IsTruckAssignedToActiveTripAsync(truckId, ct: ct))        {
            throw new ConflictException(
                "Cannot manually change the status of a truck while it is assigned to an active trip.");
        }

        var isValid = (currentStatus, newStatus) switch
        {
            (TruckStatus.Available, TruckStatus.Maintenance) => true,
            (TruckStatus.Maintenance, TruckStatus.Available) => true,
            _ => false
        };

        if (!isValid)
        {
            throw new BadRequestException(
                $"Invalid manual truck status transition from '{currentStatus}' to '{newStatus}'.");
        }
    }

    public async Task<TruckDto> UpdateStatusAsync(int id, CancellationToken ct = default) {

        var truck = await unitOfWork.Trucks.GetByIdAsync(id, ct)
        ?? throw new NotFoundException($"Truck with ID '{id}' was not found.");

        var targetStatus = truck.Status == TruckStatus.Available
            ? TruckStatus.Maintenance
            : TruckStatus.Available;

        await ValidateManualStatusTransition(id, truck.Status, targetStatus, ct);

        truck.Status = targetStatus;
        await unitOfWork.CompleteAsync(ct);

        return truck.ToTruckDto();
    }

}