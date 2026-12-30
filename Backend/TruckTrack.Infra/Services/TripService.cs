using System.Security.Cryptography;
using FluentValidation;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.DTOs.Public;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings.Trips;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class TripService(
        IUnitOfWork unitOfWork,
        IValidator<CreateTripDto> createValidator,
        IValidator<UpdateTripDto> updateValidator,
        IValidator<AssignTripDto> assignValidator,
        IValidator<CancelTripDto> cancelValidator,
        IEmailService emailService,
        IAuditService auditService) : ITripService
    {
        // FR-13: Retrieve trips with pagination, filtering, searching, and sorting.
        public async Task<PagedResultDto<TripListDto>> GetTripsAsync(
            TripQueryDto query, CancellationToken ct = default)
        {
            query = query with
            {
                Page = Math.Max(query.Page, 1),
                PageSize = Math.Clamp(query.PageSize, 1, 50)
            };

            var (trips, totalCount) = await unitOfWork.Trips.GetTripsAsync(query, ct);

            var items = trips.Select(t => t.ToTripListDto()).ToList();

            return new PagedResultDto<TripListDto>(items, totalCount, query.Page, query.PageSize);
        }

        // FR-14: Retrieve the details of a specific trip.
        public async Task<TripResponseDto> GetTripByIdAsync(int id, CancellationToken ct = default)
        {
            var trip = await GetTripOrThrowAsync(id, track: false, ct);

            return trip.ToTripResponseDto();
        }

        // FR-10: Create a trip for an active customer with valid delivery stops.
        public async Task<TripResponseDto> CreateTripAsync(CreateTripDto dto, int? actorUserId = null, CancellationToken ct = default)
        {
            await createValidator.ValidateAndThrowAsync(dto, ct);

            var customer = await unitOfWork.Customers.GetByIdAsync(dto.CustomerId, ct)
                ?? throw new NotFoundException($"Customer {dto.CustomerId} was not found.");

            if (!customer.IsActive)
                throw new BadRequestException("An inactive customer cannot be chosen for a new trip.");

            var reference = dto.Reference.Trim();

            if (await unitOfWork.Trips.ExistsByReferenceAsync(reference, ct))
                throw new ConflictException($"Trip reference '{reference}' already exists.");

            await ValidateStopsAsync(dto.ZoneIds, customer.Id, ct);

            var trip = dto.ToEntity();
            trip.Reference = reference;

            // Copy the customer's contact details unless custom values are provided for this trip.
            trip.CustomerName = ValueOrDefault(dto.CustomerName, customer.Name);
            trip.CustomerPhone = ValueOrDefault(dto.CustomerPhone, customer.Phone);
            trip.CustomerEmail = ValueOrDefault(dto.CustomerEmail, customer.Email);

            // Store planned dates in UTC.
            trip.PlannedStart = ToUtc(dto.PlannedStart);
            trip.ExpectedArrival = ToUtc(dto.ExpectedArrival);

            // Generate a secure random token for public trip tracking.
            trip.TrackingToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            await unitOfWork.Trips.AddAsync(trip, ct);
            await unitOfWork.CompleteAsync(ct);

            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.TripCreated.ToString(),
                entityName: AuditEntity.Trip.ToString(),
                entityId: trip.Id.ToString(),
                details: $"Ref={trip.Reference}, CustomerId={trip.CustomerId}",
                ct: ct);

            // Reload the trip to retrieve its related data, including zones.
            return await GetTripByIdAsync(trip.Id, ct);
        }

        // FR-10: Update trip details and replace its stops while the trip is still Planned.
        public async Task<TripResponseDto> UpdateTripAsync(int id, UpdateTripDto dto, CancellationToken ct = default)
        {
            await updateValidator.ValidateAndThrowAsync(dto, ct);

            var trip = await GetTripOrThrowAsync(id, track: true, ct);

            EnsureStatus(trip, "updated", TripStatus.Planned);

            var reference = dto.Reference.Trim();

            if (reference != trip.Reference &&
                await unitOfWork.Trips.ExistsByReferenceAsync(reference, ct))
                throw new ConflictException($"Trip reference '{reference}' already exists.");

            await ValidateStopsAsync(dto.ZoneIds, trip.CustomerId, ct);

            trip.ApplyUpdate(dto);
            trip.Reference = reference;
            trip.PlannedStart = ToUtc(dto.PlannedStart);
            trip.ExpectedArrival = ToUtc(dto.ExpectedArrival);

            // Remove the existing stops and recreate them using the new sequence.
            foreach (var oldStop in trip.TripStops.ToList())
                unitOfWork.TripStops.Delete(oldStop);

            trip.TripStops = dto.ZoneIds
                .Select((zoneId, index) => new TripStop
                {
                    TripId = trip.Id,
                    ZoneId = zoneId,
                    Sequence = index + 1
                })
                .ToList();

            await unitOfWork.CompleteAsync(ct);

            return await GetTripByIdAsync(id, ct);
        }

        // FR-11: Assign an available truck and an active driver to a planned trip.
        public async Task<TripResponseDto> AssignTripAsync(int id, AssignTripDto dto, int? actorUserId = null, CancellationToken ct = default)
        {
            await assignValidator.ValidateAndThrowAsync(dto, ct);

            var trip = await GetTripOrThrowAsync(id, track: true, ct);

            EnsureStatus(trip, "assigned", TripStatus.Planned);

            var truck = await unitOfWork.Trucks.GetByIdAsync(dto.TruckId, ct)
                ?? throw new NotFoundException($"Truck {dto.TruckId} was not found.");

            if (truck.Status != TruckStatus.Available)
                throw new ConflictException("The truck is not available.");

            await EnsureActiveDriverAsync(dto.DriverId, ct);
            await EnsureNoActiveTripAsync(dto.TruckId, dto.DriverId, trip.Id, ct);

            trip.TruckId = truck.Id;
            trip.DriverId = dto.DriverId;

            await unitOfWork.CompleteAsync(ct);
            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.TripAssigned.ToString(),
                entityName: AuditEntity.Trip.ToString(),
                entityId: trip.Id.ToString(),
                details: $"TruckId={trip.TruckId}, DriverId={trip.DriverId}",
                ct: ct);

            return await GetTripByIdAsync(id, ct);
        }

        // FR-12: Dispatch a planned trip after verifying its truck and driver assignments.
        public async Task<TripResponseDto> DispatchTripAsync(int id, CancellationToken ct = default)
        {
            var trip = await GetTripOrThrowAsync(id, track: true, ct);

            EnsureStatus(trip, "dispatched", TripStatus.Planned);

            if (trip.TruckId is null || trip.DriverId is null)
                throw new BadRequestException("A truck and a driver are required before dispatching.");

            // Recheck availability because assignments may have changed since the trip was assigned.
            if (trip.Truck!.Status != TruckStatus.Available)
                throw new ConflictException("The truck is not available.");

            await EnsureActiveDriverAsync(trip.DriverId.Value, ct);
            await EnsureNoActiveTripAsync(trip.TruckId.Value, trip.DriverId.Value, trip.Id, ct);

            trip.Status = TripStatus.Dispatched;

            // FR-24: Notify the assigned driver that the trip has been dispatched.
            await AddNotificationAsync(trip.DriverId.Value, "Trip assigned",
                $"Trip {trip.Reference} has been dispatched to you.", trip.Id, ct);

            await unitOfWork.CompleteAsync(ct);

            return await GetTripByIdAsync(id, ct);
        }

        // FR-15: Allow the assigned driver to start a dispatched trip.
        public async Task<TripResponseDto> StartTripAsync(int id, int driverId, CancellationToken ct = default)
        {
            var trip = await GetDriverTripOrThrowAsync(id, driverId, track: true, ct);

            EnsureStatus(trip, "started", TripStatus.Dispatched);

            var truck = trip.Truck
                ?? throw new BadRequestException("The trip has no truck.");

            // Ensure the assigned truck is still available before starting the trip.
            if (truck.Status != TruckStatus.Available)
                throw new ConflictException("The truck is not available.");

            trip.Status = TripStatus.InTransit;
            trip.StartedAt = DateTime.UtcNow;
            truck.Status = TruckStatus.OnTrip;

            // FR-24: Notify dispatchers that the trip has started.
            await NotifyDispatchersAsync("Trip started", $"Trip {trip.Reference} has started.", trip.Id, ct);

            // Save the trip, truck status, and notifications together.
            await unitOfWork.CompleteAsync(ct);

            // FR-24: Email the customer a public tracking link after the trip starts.
            await emailService.SendTripStartedEmailAsync(
                trip.CustomerEmail, trip.CustomerName, trip.Reference, trip.TrackingToken, ct);

            return await GetTripByIdAsync(id, ct);
        }

        // Move a delivered trip to Completed and release its truck when appropriate.
        public async Task<TripResponseDto> CompleteTripAsync(int id, CancellationToken ct = default)
        {
            var trip = await GetTripOrThrowAsync(id, track: true, ct);

            EnsureStatus(trip, "closed", TripStatus.Delivered);

            trip.Status = TripStatus.Completed;
            trip.CompletedAt = DateTime.UtcNow;

            // Release the truck only if it is not assigned to another active trip.
            if (trip.Truck is { Status: TruckStatus.OnTrip } truck &&
                !await unitOfWork.Trips.IsTruckAssignedToActiveTripAsync(truck.Id, trip.Id, ct))
            {
                truck.Status = TruckStatus.Available;
            }

            await unitOfWork.CompleteAsync(ct);

            return await GetTripByIdAsync(id, ct);
        }

        // Allow cancellation only while the trip is Planned or Dispatched.
        public async Task<TripResponseDto> CancelTripAsync(int id, CancelTripDto dto, int? actorUserId = null, CancellationToken ct = default)
        {
            await cancelValidator.ValidateAndThrowAsync(dto, ct);

            var trip = await GetTripOrThrowAsync(id, track: true, ct);

            EnsureStatus(trip, "cancelled", TripStatus.Planned, TripStatus.Dispatched);

            trip.Status = TripStatus.Cancelled;
            trip.CancelReason = dto.CancelReason.Trim();

            // FR-24: Notify the assigned driver if the trip has a driver.
            if (trip.DriverId is int driverId)
                await AddNotificationAsync(driverId, "Trip cancelled",
                    $"Trip {trip.Reference} was cancelled.", trip.Id, ct);

            await unitOfWork.CompleteAsync(ct);
            await auditService.RecordAsync(
                userId: actorUserId,
                action: AuditAction.TripCancelled.ToString(),
                entityName: AuditEntity.Trip.ToString(),
                entityId: trip.Id.ToString(),
                details: $"Ref={trip.Reference}, Reason={trip.CancelReason}",
                ct: ct);

            return await GetTripByIdAsync(id, ct);
        }

        // FR-15: Retrieve trips belonging only to the authenticated driver
        public Task<PagedResultDto<TripListDto>> GetMyTripsAsync(
            int driverId, TripQueryDto query, CancellationToken ct = default)
        {
            // Override the DriverId filter to prevent access to another driver's trips.
            return GetTripsAsync(query with { DriverId = driverId }, ct);
        }

        // FR-15: Retrieve a specific trip only if it belongs to the authenticated driver.
        public async Task<TripResponseDto> GetMyTripByIdAsync(
            int id, int driverId, CancellationToken ct = default)
        {
            var trip = await GetDriverTripOrThrowAsync(id, driverId, track: false, ct);

            return trip.ToTripResponseDto();
        }

        // FR-23: Provide public trip tracking without requiring authentication.
        public async Task<PublicTripTrackingDto> GetPublicTrackingAsync(
            string token, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(token))
                throw new NotFoundException("Tracking link was not found.");

            var normalizedToken = token.Trim();

            var trip = await unitOfWork.Trips.GetByTrackingTokenAsync(normalizedToken, ct)
                ?? throw new NotFoundException("Tracking link was not found.");

            // Expire the tracking link 24 hours after the trip is completed.
            if (trip.Status == TripStatus.Completed &&
                trip.CompletedAt?.AddHours(24) <= DateTime.UtcNow)
                throw new NotFoundException("Tracking link has expired.");

            var lastPing = await unitOfWork.LocationPings.GetLatestByTripIdAsync(trip.Id, ct);

            var stops = trip.TripStops
                .OrderBy(s => s.Sequence)
                .Select(s => new PublicTripStopDto(
                    s.Sequence,
                    s.Zone!.Name,
                    s.Zone.Latitude,
                    s.Zone.Longitude,
                    s.ArrivedAt))
                .ToList();

            var lastPosition = lastPing is null
                ? null
                : new PublicLocationDto(lastPing.Latitude, lastPing.Longitude, lastPing.RecordedAt);

            return new PublicTripTrackingDto(trip.Status, stops, lastPosition, trip.ExpectedArrival);
        }

        // ---------- Private helper methods ----------

        // Retrieve a trip with its related details or throw an exception if it does not exist.
        private async Task<Trip> GetTripOrThrowAsync(int id, bool track, CancellationToken ct)
        {
            return await unitOfWork.Trips.GetTripWithDetailsAsync(id, track, ct)
                ?? throw new NotFoundException($"Trip {id} was not found.");
        }

        // Ensure that a driver can access only their own trips.
        private async Task<Trip> GetDriverTripOrThrowAsync(
            int id, int driverId, bool track, CancellationToken ct)
        {
            var trip = await GetTripOrThrowAsync(id, track, ct);

            if (trip.DriverId != driverId)
                throw new NotFoundException($"Trip {id} was not found.");

            return trip;
        }

        // Validate that the trip is currently in one of the allowed statuses for the requested action.
        private static void EnsureStatus(Trip trip, string action, params TripStatus[] allowed)
        {
            if (!allowed.Contains(trip.Status))
                throw new BadRequestException($"A {trip.Status} trip cannot be {action}.");
        }

        // FR-10: Validate that all selected zones exist and are allowed for the trip's customer.
        private async Task ValidateStopsAsync(List<int> zoneIds, int customerId, CancellationToken ct)
        {
            var hasDeliveryStop = false;

            foreach (var zoneId in zoneIds)
            {
                var zone = await unitOfWork.Zones.GetByIdAsync(zoneId, ct)
                    ?? throw new BadRequestException($"Zone {zoneId} does not exist.");

                if (zone.Type == ZoneType.Restricted)
                    throw new BadRequestException($"Restricted zone '{zone.Name}' cannot be a stop.");

                if (zone.Type == ZoneType.Delivery)
                {
                    if (zone.CustomerId != customerId)
                        throw new BadRequestException(
                            $"Delivery zone '{zone.Name}' does not belong to the trip's customer.");

                    hasDeliveryStop = true;
                }
            }

            if (!hasDeliveryStop)
                throw new BadRequestException("The trip needs at least one Delivery stop.");
        }

        // Ensure that the selected user is an active user with the Driver role.
        private async Task EnsureActiveDriverAsync(int driverId, CancellationToken ct)
        {
            var driver = await unitOfWork.Users.GetByIdWithRoleAsync(driverId, ct)
                ?? throw new NotFoundException($"Driver {driverId} was not found.");

            if (driver.Role.Name != RoleType.Driver)
                throw new BadRequestException("The selected user is not a driver.");

            if (!driver.IsActive)
                throw new BadRequestException("The driver is not active.");
        }

        // FR-11: Prevent assigning a truck or driver who already has another active trip.
        private async Task EnsureNoActiveTripAsync(
            int truckId, int driverId, int tripId, CancellationToken ct)
        {
            if (await unitOfWork.Trips.IsTruckAssignedToActiveTripAsync(truckId, tripId, ct))
                throw new ConflictException("The truck is already on an active trip.");

            if (await unitOfWork.Trips.IsDriverAssignedToActiveTripAsync(driverId, tripId, ct))
                throw new ConflictException("The driver is already on an active trip.");
        }

        // FR-24: Create an in-app notification for a specific user.
        private async Task AddNotificationAsync(int userId, string title, string message, int tripId, CancellationToken ct)
        {
            await unitOfWork.Notifications.AddAsync(new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Link = $"/trips/{tripId}"
            }, ct);
        }

        // FR-24: Notify all active dispatchers about a trip event.
        private async Task NotifyDispatchersAsync(string title, string message, int tripId, CancellationToken ct)
        {
            var users = await unitOfWork.Users.GetAllWithRolesAsync(ct);

            foreach (var user in users.Where(u => u.IsActive && u.Role.Name == RoleType.Dispatcher))
                await AddNotificationAsync(user.Id, title, message, tripId, ct);
        }

        // Return the provided value after trimming, or use the customer's default value.
        private static string ValueOrDefault(string? value, string fallback) =>
            string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();

        // Convert a date to UTC before storing it.
        private static DateTime ToUtc(DateTime date) => date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc)
        };
    }
}