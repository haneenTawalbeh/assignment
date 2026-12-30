using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class LocationTrackingService(
        IUnitOfWork unitOfWork,
        ILiveTrackingNotifier liveTrackingNotifier,
        IAlertService alertService,
        IValidator<LocationPingRequestDto> pingValidator) : ILocationTrackingService
    {
        public async Task<LocationPingResponseDto> RecordPingAsync(
            int driverId,
            LocationPingRequestDto dto,
            CancellationToken ct = default)
        {
            await pingValidator.ValidateAndThrowAsync(dto, ct);

            // 1. Get the trip and check driver ownership and InTransit status
            var trip = await unitOfWork.Trips.GetTripWithDetailsAsync(dto.TripId, track: false, ct: ct)
                ?? throw new NotFoundException($"Trip with ID {dto.TripId} was not found.");

            if (trip.DriverId != driverId)
            {
                throw new ForbiddenException("You are not assigned to this trip.");
            }

            if (trip.Status != TripStatus.InTransit)
            {
                throw new BadRequestException("Location pings can only be recorded for trips with status InTransit.");
            }

            var recordedAt = DateTime.UtcNow;

            // 2. Save the ping to the database
            var ping = new LocationPing
            {
                TripId = trip.Id,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                SpeedKmh = dto.SpeedKmh,
                RecordedAt = recordedAt
            };

            await unitOfWork.LocationPings.AddAsync(ping, ct);

            // 3. Determine if the truck has arrived at any of the trip's stops
            var orderedStops = await unitOfWork.TripStops.GetByTripIdOrderedAsync(
                trip.Id, track: true, ct: ct);

            foreach (var stop in orderedStops.Where(s => s.ArrivedAt == null && s.Zone != null))
            {
                var isInside = GeoHelper.IsWithinRadius(
                    dto.Latitude, dto.Longitude,
                    stop.Zone!.Latitude, stop.Zone.Longitude,
                    stop.Zone.RadiusMeters);

                if (isInside)
                {
                    stop.ArrivedAt = recordedAt;
                    unitOfWork.TripStops.Update(stop);
                }
            }

            await unitOfWork.CompleteAsync(ct);

            // 4. Evaluate automatic alerts (speeding > 90 km/h or restricted zone entry)
            await alertService.CheckSpeedAsync(ping, ct);
            await alertService.CheckRestrictedZoneAsync(ping, ct);

            // Re-query trip alerts after evaluation so newly created alerts are included
            var tripAlerts = await unitOfWork.Alerts.GetByTripIdAsync(trip.Id);
            var hasOpenAlert = tripAlerts.Any(a => a.Status == AlertStatus.Open);

            // 5. Broadcast live update via SignalR to dispatchers
            var liveUpdate = new LiveTruckUpdateDto(
                TripId: trip.Id,
                TripReference: trip.Reference,
                TruckId: trip.TruckId ?? 0,
                PlateNumber: trip.Truck?.PlateNumber ?? string.Empty,
                DriverName: trip.Driver?.FullName ?? string.Empty,
                Latitude: ping.Latitude,
                Longitude: ping.Longitude,
                SpeedKmh: ping.SpeedKmh,
                HasOpenAlert: hasOpenAlert,
                LastUpdated: ping.RecordedAt
            );

            await liveTrackingNotifier.BroadcastLocationUpdateAsync(liveUpdate, ct);

            return new LocationPingResponseDto(
                TripId: ping.TripId,
                Latitude: ping.Latitude,
                Longitude: ping.Longitude,
                SpeedKmh: ping.SpeedKmh,
                RecordedAt: ping.RecordedAt
            );
        }

        public async Task<List<LiveTruckUpdateDto>> GetLatestActiveLocationsAsync(
            CancellationToken ct = default)
        {
            var latestPings = await unitOfWork.LocationPings.GetLatestPingsForActiveTripsAsync(ct);

            return latestPings
                .Where(p => p.Trip != null && p.Trip.Status == TripStatus.InTransit)
                .OrderByDescending(p => p.RecordedAt)
                .ThenByDescending(p => p.Id)
                .DistinctBy(p => p.TripId)
                .Select(p => new LiveTruckUpdateDto(
                    TripId: p.TripId,
                    TripReference: p.Trip!.Reference,
                    TruckId: p.Trip.TruckId ?? 0,
                    PlateNumber: p.Trip.Truck?.PlateNumber ?? string.Empty,
                    DriverName: p.Trip.Driver?.FullName ?? string.Empty,
                    Latitude: p.Latitude,
                    Longitude: p.Longitude,
                    SpeedKmh: p.SpeedKmh,
                    HasOpenAlert: p.Trip.Alerts.Any(a => a.Status == AlertStatus.Open),
                    LastUpdated: p.RecordedAt
                ))
                .ToList();
        }

        public async Task<List<LocationPingResponseDto>> GetTripRouteHistoryAsync(
            int tripId,
            int currentUserId,
            RoleType currentUserRole,
            CancellationToken ct = default)
        {
            var trip = await unitOfWork.Trips.GetByIdAsync(tripId, ct)
                ?? throw new NotFoundException($"Trip with ID {tripId} was not found.");

            if (currentUserRole == RoleType.Driver && trip.DriverId != currentUserId)
            {
                throw new ForbiddenException("You are not assigned to this trip.");
            }

            var pings = await unitOfWork.LocationPings.GetRouteHistoryByTripIdAsync(tripId, ct);

            return pings
                .Select(p => new LocationPingResponseDto(
                    TripId: p.TripId,
                    Latitude: p.Latitude,
                    Longitude: p.Longitude,
                    SpeedKmh: p.SpeedKmh,
                    RecordedAt: p.RecordedAt
                ))
                .ToList();
        }
    }
}