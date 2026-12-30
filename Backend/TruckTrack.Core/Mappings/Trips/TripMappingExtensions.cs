using TruckTrack.Core.DTOs.Tracking;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings.Trips;

// AssignTripDto, CancelTripDto, ProofOfDeliveryDto and TripQueryDto are consumed directly in the service layer.
public static class TripMappingExtensions
{
    // Maps Trip entity to TripResponseDto.
    public static TripResponseDto ToTripResponseDto(this Trip trip)
    {
        return new TripResponseDto(
            Id: trip.Id,
            Reference: trip.Reference,
            CustomerId: trip.CustomerId,
            TruckId: trip.TruckId,
            TruckModel: trip.Truck?.Model,
            DriverId: trip.DriverId,
            CustomerName: trip.CustomerName,
            CustomerPhone: trip.CustomerPhone,
            CustomerEmail: trip.CustomerEmail,
            PlannedStart: trip.PlannedStart,
            ExpectedArrival: trip.ExpectedArrival,
            StartedAt: trip.StartedAt,
            DeliveredAt: trip.DeliveredAt,
            Status: trip.Status,
            CancelReason: trip.CancelReason,
            TrackingToken: trip.TrackingToken,
            Stops: trip.TripStops
                .OrderBy(stop => stop.Sequence)
                .Select(stop => stop.ToTripStopDto())
                .ToList(),
            Route: trip.LocationPings
                .OrderBy(ping => ping.RecordedAt)
                .Select(ping => ping.ToLocationPingResponseDto())
                .ToList(),
            Alerts: trip.Alerts
                .OrderByDescending(alert => alert.CreatedAt)
                .Select(alert => alert.ToTripAlertDto())
                .ToList()
        );
    }

    // Maps Trip entity to TripListDto.
    public static TripListDto ToTripListDto(this Trip trip)
    {
        return new TripListDto(
            Id: trip.Id,
            Reference: trip.Reference,
            CustomerName: trip.CustomerName,
            TruckId: trip.TruckId,
            DriverId: trip.DriverId,
            PlannedStart: trip.PlannedStart,
            ExpectedArrival: trip.ExpectedArrival,
            Status: trip.Status
        );
    }

    // Maps TripStop entity to TripStopDto. Requires TripStop.Zone to be loaded.
    public static TripStopDto ToTripStopDto(this TripStop stop)
    {
        var zone = stop.Zone
            ?? throw new InvalidOperationException(
                $"Zone was not loaded for trip stop {stop.Id}.");

        return new TripStopDto(
            Id: stop.Id,
            ZoneId: stop.ZoneId,
            ZoneName: zone.Name,
            ZoneType: zone.Type,
            Latitude: zone.Latitude,
            Longitude: zone.Longitude,
            RadiusMeters: zone.RadiusMeters,
            Sequence: stop.Sequence,
            ArrivedAt: stop.ArrivedAt,
            ReceiverName: stop.ReceiverName,
            PodPhotoUrl: stop.PodPhotoUrl
        );
    }

    // Maps Alert entity to TripAlertDto.
    public static TripAlertDto ToTripAlertDto(this Alert alert)
    {
        return new TripAlertDto(
            Id: alert.Id,
            Type: alert.Type,
            Message: alert.Message,
            Latitude: alert.Latitude,
            Longitude: alert.Longitude,
            Status: alert.Status,
            CreatedAt: alert.CreatedAt,
            ResolutionNote: alert.ResolutionNote
        );
    }

    // Maps LocationPing entity to LocationPingResponseDto.
    public static LocationPingResponseDto ToLocationPingResponseDto(
        this LocationPing ping)
    {
        return new LocationPingResponseDto(
            TripId: ping.TripId,
            Latitude: ping.Latitude,
            Longitude: ping.Longitude,
            SpeedKmh: ping.SpeedKmh,
            RecordedAt: ping.RecordedAt
        );
    }

    // Maps CreateTripDto to Trip entity.
    public static Trip ToEntity(this CreateTripDto dto)
    {
        var trip = new Trip
        {
            Reference = dto.Reference,
            CustomerId = dto.CustomerId,
            CustomerName = dto.CustomerName ?? string.Empty,
            CustomerPhone = dto.CustomerPhone ?? string.Empty,
            CustomerEmail = dto.CustomerEmail ?? string.Empty,
            PlannedStart = dto.PlannedStart,
            ExpectedArrival = dto.ExpectedArrival
        };

        trip.SetStops(dto.ZoneIds);

        return trip;
    }

    // Applies the basic trip fields from UpdateTripDto.
    // dto.ZoneIds is not applied here: the service layer updates TripStops.
    public static void ApplyUpdate(this Trip trip, UpdateTripDto dto)
    {
        trip.Reference = dto.Reference;
        trip.CustomerName = KeepIfBlank(dto.CustomerName, trip.CustomerName);
        trip.CustomerPhone = KeepIfBlank(dto.CustomerPhone, trip.CustomerPhone);
        trip.CustomerEmail = KeepIfBlank(dto.CustomerEmail, trip.CustomerEmail);
        trip.PlannedStart = dto.PlannedStart;
        trip.ExpectedArrival = dto.ExpectedArrival;
    }

    // Adds the stops of a new trip, numbering them by their order in the list.
    private static void SetStops(this Trip trip, IEnumerable<int> zoneIds)
    {
        trip.TripStops.AddRange(zoneIds.Select((zoneId, index) => new TripStop
        {
            ZoneId = zoneId,
            Sequence = index + 1
        }));
    }

    // Keeps the current value when the new one is null or blank.
    private static string KeepIfBlank(string? value, string current) =>
        string.IsNullOrWhiteSpace(value) ? current : value;
}
