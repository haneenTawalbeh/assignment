using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings.Zones
{
    public static class ZoneMappings
    {
        public static ZoneDto ToZoneDto(this Zone zone, string? customerName = null) =>
            new(
                zone.Id,
                zone.CustomerId,
                customerName?? zone.Customer?.Name,
                zone.Name,
                zone.Type,
                zone.Latitude,
                zone.Longitude,
                zone.RadiusMeters

                );

        public static Zone ToEntity(this CreateZoneDto dto) =>
            new()
            {
                Name = dto.Name.Trim(),
                Type = dto.Type,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                RadiusMeters = dto.RadiusMeters,
                CustomerId = dto.CustomerId

            };

        public static void ApplyUpdate(this Zone zone,UpdateZoneDto dto)
        {
            zone.Name = dto.Name.Trim();
            zone.Type = dto.Type;
            zone.Latitude = dto.Latitude;
            zone.Longitude = dto.Longitude;
            zone.RadiusMeters = dto.RadiusMeters;
            zone.CustomerId = dto.CustomerId;

        }


    }
}
