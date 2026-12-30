using System;
using System.Linq;
using TruckTrack.Core.DTOs.Public;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings.Public;

public static class PublicMappingExtensions
{
    // Maps Trip entity to PublicTripTrackingDto.
   public static PublicTripTrackingDto ToPublicTripTrackingDto(this Trip trip,LocationPing? lastPing)
   {
        return new PublicTripTrackingDto(
            Status: trip.Status,
            Stops: trip.TripStops
                .OrderBy(stop => stop.Sequence)
                .Select(stop => stop.ToPublicTripStopDto())
                .ToList(),
            LastPosition: lastPing?.ToPublicLocationDto(),
            ExpectedArrival: trip.ExpectedArrival
        );
    }

    // Maps TripStop entity to PublicTripStopDto.
    public static PublicTripStopDto ToPublicTripStopDto(this TripStop stop)
    {
        var zone = stop.Zone
            ?? throw new InvalidOperationException(
                $"Zone was not loaded for trip stop {stop.Id}.");

        return new PublicTripStopDto(
            Sequence: stop.Sequence,
            ZoneName: zone.Name,
            Latitude: zone.Latitude,
            Longitude: zone.Longitude,
            ArrivedAt: stop.ArrivedAt
        );
    }

    // Maps LocationPing entity to PublicLocationDto.
    public static PublicLocationDto ToPublicLocationDto(this LocationPing ping)
    {
        return new PublicLocationDto(
            Latitude: ping.Latitude,
            Longitude: ping.Longitude,
            RecordedAt: ping.RecordedAt
        );
    }
}
