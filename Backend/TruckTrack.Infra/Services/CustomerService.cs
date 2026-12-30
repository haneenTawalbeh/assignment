using FluentValidation;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Mappings.Customers;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class CustomerService(
        IUnitOfWork unitOfWork,
        IValidator<CreateCustomerDto> createValidator,
        IValidator<UpdateCustomerDto> updateValidator,
        IAuditService auditService) : ICustomerService
    {
        public async Task<PagedResultDto<CustomerDto>> GetCustomersAsync(
            CustomerQueryParamsDto queryParams, CancellationToken ct = default)
        {
            var result = await unitOfWork.Customers.GetPagedAsync(queryParams, ct);

            var items = result.Items
                .Select(customer => customer.ToCustomerDto())
                .ToList();

            return new PagedResultDto<CustomerDto>(
                items,
                result.TotalCount,
                result.PageNumber,
                result.PageSize);
        }

        public async Task<CustomerDetailsDto> GetCustomerByIdAsync(int id, CancellationToken ct = default)
        {
            var customer = await GetCustomerWithZonesOrThrowAsync(id, track: false, ct);
            return customer.ToDetailsDto();
        }

        public async Task<CustomerDetailsDto> CreateCustomerAsync(
            CreateCustomerDto dto, int? actorUserId = null, CancellationToken ct = default)
        {
            await createValidator.ValidateAndThrowAsync(dto, ct);

            var customer = dto.ToEntity();

            await unitOfWork.Customers.AddAsync(customer, ct);
            await unitOfWork.CompleteAsync(ct);

            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.CustomerCreated.ToString(),
                entityName: AuditEntity.Customer.ToString(),
                entityId: customer.Id.ToString(),
                details: $"Name={customer.Name}");

            return customer.ToDetailsDto();
        }

        public async Task<CustomerDetailsDto> UpdateCustomerAsync(
            int id, UpdateCustomerDto dto, int? actorUserId = null, CancellationToken ct = default)
        {
            await updateValidator.ValidateAndThrowAsync(dto, ct);

            var customer = await GetCustomerWithZonesOrThrowAsync(id, track: true, ct);

            customer.ApplyUpdate(dto);

            unitOfWork.Customers.Update(customer);
            await unitOfWork.CompleteAsync(ct);

            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.CustomerUpdated.ToString(),
                entityName: AuditEntity.Customer.ToString(),
                entityId: customer.Id.ToString(),
                details: $"Name={customer.Name}");

            return customer.ToDetailsDto();
        }

        public async Task DeleteCustomerAsync(
            int id, int? actorUserId = null, CancellationToken ct = default)
        {
            var customer = await GetCustomerWithZonesOrThrowAsync(id, track: true, ct);

            if (await unitOfWork.Customers.HasTripsAsync(id, ct))
                throw new ConflictException(
                    "Customer has existing trips and cannot be deleted. Deactivate the customer instead.");

            foreach (var zone in customer.Zones.ToList())
            {
                if (await unitOfWork.Zones.IsZoneInUseByTripsAsync(zone.Id, ct))
                    throw new ConflictException(
                        $"Customer cannot be deleted because delivery zone '{zone.Name}' is used by existing trip stops.");

                unitOfWork.Zones.Delete(zone);
            }

            unitOfWork.Customers.Delete(customer);
            await unitOfWork.CompleteAsync(ct);

            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.CustomerDeleted.ToString(),
                entityName: AuditEntity.Customer.ToString(),
                entityId: id.ToString(),
                details: $"Name={customer.Name}");
        }

        public async Task<CustomerDetailsDto> DeactivateCustomerAsync(
            int id, int? actorUserId = null, CancellationToken ct = default)
        {
            var customer = await GetCustomerWithZonesOrThrowAsync(id, track: true, ct);

            customer.IsActive = false;

            unitOfWork.Customers.Update(customer);
            await unitOfWork.CompleteAsync(ct);

            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.CustomerDeactivated.ToString(),
                entityName: AuditEntity.Customer.ToString(),
                entityId: customer.Id.ToString(),
                details: $"Name={customer.Name}");

            return customer.ToDetailsDto();
        }

        private async Task<Customer> GetCustomerWithZonesOrThrowAsync(int id, bool track, CancellationToken ct = default)
        {
            return await unitOfWork.Customers.GetByIdWithZonesAsync(id, track, ct)
                ?? throw new NotFoundException($"Customer {id} was not found.");
        }
    }
}