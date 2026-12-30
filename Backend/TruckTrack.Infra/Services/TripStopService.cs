using FluentValidation;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Mappings.Trips;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class TripStopService(
        IUnitOfWork unitOfWork,
        IValidator<ProofOfDeliveryDto> podValidator,
        IEmailService emailService) : ITripStopService
    {
        // Retrieve all stops belonging to a trip in their assigned sequence.
        public async Task<List<TripStopDto>> GetTripStopsAsync(int tripId, CancellationToken ct = default)
        {
            await GetTripOrThrowAsync(tripId, ct);

            var stops = await unitOfWork.TripStops.GetByTripIdOrderedAsync(tripId, ct: ct);

            return stops.Select(s => s.ToTripStopDto()).ToList();
        }

        // Retrieve a specific stop along with its related zone details.
        public async Task<TripStopDto> GetTripStopByIdAsync(
            int tripId, int stopId, CancellationToken ct = default)
        {
            var stop = await unitOfWork.TripStops.GetStopWithZoneAsync(tripId, stopId, ct: ct)
                ?? throw new NotFoundException($"Stop {stopId} was not found in trip {tripId}.");

            return stop.ToTripStopDto();
        }

        // Allow stop reordering only while the trip is Planned.
        public async Task ReorderStopsAsync(int tripId, List<int> stopIds, CancellationToken ct = default)
        {
            var trip = await GetTripOrThrowAsync(tripId, ct);

            if (trip.Status != TripStatus.Planned)
                throw new BadRequestException("Stops can only be reordered while the trip is Planned.");

            var stops = await unitOfWork.TripStops.GetByTripIdOrderedAsync(tripId, track: true, ct: ct);

            // Ensure the request contains every stop exactly once.
            if (stopIds is null ||
                stopIds.Count != stops.Count ||
                !stopIds.ToHashSet().SetEquals(stops.Select(s => s.Id)))
            {
                throw new BadRequestException("The list must contain every stop of the trip exactly once.");
            }

            // Use two saves within a transaction to avoid conflicts with the unique (TripId, Sequence) index.
            await unitOfWork.BeginTransactionAsync(ct);

            try
            {
                // Assign temporary negative sequence values to avoid duplicate sequence numbers.
                foreach (var stop in stops)
                    stop.Sequence = -stop.Id;

                await unitOfWork.CompleteAsync(ct);

                // Apply the new sequence based on the order provided in the request.
                foreach (var stop in stops)
                    stop.Sequence = stopIds.IndexOf(stop.Id) + 1;

                await unitOfWork.CompleteAsync(ct);
                await unitOfWork.CommitTransactionAsync(ct);
            }
            catch
            {
                // Roll back all changes if reordering fails.
                await unitOfWork.RollbackTransactionAsync(ct);
                throw;
            }
        }

        // FR-19: Record the arrival time when a truck reaches a trip stop.
        public async Task<TripStopDto> MarkStopArrivedAsync(
            int tripId, int stopId, CancellationToken ct = default)
        {
            var trip = await GetTripOrThrowAsync(tripId, ct);

            if (trip.Status != TripStatus.InTransit)
                throw new BadRequestException("A stop can only be marked arrived while the trip is InTransit.");

            var stop = await unitOfWork.TripStops.GetStopWithZoneAsync(tripId, stopId, track: true, ct: ct)
                ?? throw new NotFoundException($"Stop {stopId} was not found in trip {tripId}.");

            // Prevent duplicate arrival records when GPS updates are received repeatedly.
            if (stop.ArrivedAt is null)
            {
                stop.ArrivedAt = DateTime.UtcNow;

                // FR-24: Notify dispatchers when the truck arrives at a stop.
                await NotifyDispatchersAsync(
                    "Stop arrived", $"Trip {trip.Reference} arrived at stop {stop.Sequence}.", trip.Id, ct);

                await unitOfWork.CompleteAsync(ct);
            }

            return stop.ToTripStopDto();
        }

        // FR-20: Submit proof of delivery for a delivery stop and update the trip when all deliveries are completed.
        public async Task<TripStopDto> SubmitProofOfDeliveryAsync(
            int tripId, int driverId, ProofOfDeliveryDto dto, string podPhotoUrl, CancellationToken ct = default)
        {
            await podValidator.ValidateAndThrowAsync(dto, ct);

            if (string.IsNullOrWhiteSpace(podPhotoUrl))
                throw new BadRequestException("Proof of delivery photo is required.");

            var trip = await unitOfWork.Trips.GetTripWithDetailsAsync(tripId, track: true, ct: ct);

            // Ensure that the authenticated driver owns the requested trip.
            if (trip is null || trip.DriverId != driverId)
                throw new NotFoundException($"Trip {tripId} was not found.");

            if (trip.Status != TripStatus.InTransit)
                throw new BadRequestException("Proof of delivery is only allowed while the trip is InTransit.");

            var stop = trip.TripStops.FirstOrDefault(s => s.Id == dto.TripStopId)
                ?? throw new NotFoundException($"Stop {dto.TripStopId} was not found in trip {tripId}.");

            // Proof of delivery is accepted only for Delivery stops.
            if (stop.Zone?.Type != ZoneType.Delivery)
                throw new BadRequestException("Proof of delivery is only for Delivery stops.");

            // The truck must have arrived at the stop before proof can be submitted.
            if (stop.ArrivedAt is null)
                throw new BadRequestException("Proof of delivery cannot be submitted before arrival at the stop.");

            // Prevent submitting proof of delivery more than once for the same stop.
            if (!string.IsNullOrWhiteSpace(stop.PodPhotoUrl))
                throw new ConflictException("This stop already has a proof of delivery.");

            stop.ReceiverName = dto.ReceiverName.Trim();
            stop.PodPhotoUrl = podPhotoUrl.Trim();

            var deliveryStops = trip.TripStops
                .Where(s => s.Zone?.Type == ZoneType.Delivery)
                .ToList();

            var allDelivered = deliveryStops.Count > 0 &&
                deliveryStops.All(s =>
                    !string.IsNullOrWhiteSpace(s.PodPhotoUrl) &&
                    !string.IsNullOrWhiteSpace(s.ReceiverName));

            if (allDelivered)
            {
                trip.Status = TripStatus.Delivered;
                trip.DeliveredAt = DateTime.UtcNow;

                // FR-24: Notify dispatchers when all delivery stops have been completed.
                await NotifyDispatchersAsync(
                    "Trip delivered", $"Trip {trip.Reference} has been delivered.", trip.Id, ct);
            }

            // Save the proof, trip status, and notifications together.
            await unitOfWork.CompleteAsync(ct);

            // FR-24: Email the customer after all delivery stops have been completed and changes are saved.
            if (allDelivered)
            {
                await emailService.SendTripDeliveredEmailAsync(
                    trip.CustomerEmail, trip.CustomerName, trip.Reference, ct);
            }

            return stop.ToTripStopDto();
        }

        // ---------- Private helper methods ----------

        // Retrieve a trip or throw an exception if it does not exist.
        private async Task<Trip> GetTripOrThrowAsync(int tripId, CancellationToken ct)
        {
            return await unitOfWork.Trips.GetByIdAsync(tripId, ct)
                ?? throw new NotFoundException($"Trip {tripId} was not found.");
        }

        // FR-24: Send an in-app notification to all active dispatchers.
        private async Task NotifyDispatchersAsync(
            string title, string message, int tripId, CancellationToken ct)
        {
            var users = await unitOfWork.Users.GetAllWithRolesAsync(ct);

            foreach (var user in users.Where(u => u.IsActive && u.Role?.Name == RoleType.Dispatcher))
            {
                await unitOfWork.Notifications.AddAsync(new Notification
                {
                    UserId = user.Id,
                    Title = title,
                    Message = message,
                    Link = $"/trips/{tripId}"
                }, ct);
            }
        }
    }
}