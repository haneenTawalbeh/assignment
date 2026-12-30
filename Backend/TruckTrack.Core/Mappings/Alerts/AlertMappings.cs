using System;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Mappings.Alerts
{
    public static class AlertMappingExtensions
    {
        // Maps Alert entity to AlertResponseDto.
        public static AlertResponseDto ToAlertResponseDto(this Alert alert)
        {
            var trip = alert.Trip
                ?? throw new InvalidOperationException(
                    $"Trip was not loaded for alert {alert.Id}.");

            return new AlertResponseDto(
                Id: alert.Id,
                TripId: alert.TripId,
                Type: alert.Type,
                Message: alert.Message,
                Latitude: alert.Latitude,
                Longitude: alert.Longitude,
                Status: alert.Status,
                CreatedAt: alert.CreatedAt,
                HandledById: alert.HandledById,
                HandledByName: alert.HandledBy?.FullName,
                TripReference: trip.Reference,
                ResolutionNote: alert.ResolutionNote
            );
        }
    }
}