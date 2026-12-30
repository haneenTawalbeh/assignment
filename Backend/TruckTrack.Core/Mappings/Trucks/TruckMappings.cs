using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Mappings.Trucks
{
    public static class TruckMappings
    {
        public static TruckDto ToTruckDto(this Truck truck) =>
            new(
                truck.Id,
                truck.PlateNumber,
                truck.Model,
                truck.CapacityTons,
                truck.Status,
                truck.PhotoUrl

                );

        public static Truck ToEntity(this CreateTruckDto dto) =>
            new()
            {
                PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant(),
                Model=dto.Model.Trim(),
                CapacityTons = dto.CapacityTons,
                Status = TruckStatus.Available,
                PhotoUrl = string.IsNullOrWhiteSpace(dto.PhotoUrl) ? null : dto.PhotoUrl.Trim()
            };

        public static void ApplyUpdate(this Truck truck, UpdateTruckDto dto)
            {
                truck.PlateNumber = dto.PlateNumber.Trim().ToUpperInvariant();
                truck.Model = dto.Model.Trim();
                truck.CapacityTons = dto.CapacityTons;
                truck.Status = dto.Status!.Value;
                if (!string.IsNullOrWhiteSpace(dto.PhotoUrl))
                   truck.PhotoUrl = dto.PhotoUrl.Trim();
        }

    }
}
