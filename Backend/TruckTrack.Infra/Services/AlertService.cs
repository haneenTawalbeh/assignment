
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Mappings.Alerts;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class AlertService(
        IUnitOfWork unitOfWork,
        ILiveTrackingNotifier liveTrackingNotifier,
        INotificationService notificationService,
        IAuditService auditService) : IAlertService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILiveTrackingNotifier _liveTrackingNotifier = liveTrackingNotifier;
        private readonly INotificationService _notificationService = notificationService;

        // FR-21: Create a Speeding alert when speed exceeds 90 km/h.
        public async Task<AlertResponseDto?> CheckSpeedAsync(LocationPing ping, CancellationToken ct = default)
        {
            if (ping.SpeedKmh <= 90)
                return null;

            var duplicateAlerts = await _unitOfWork.Alerts.FindAsync(
                a => a.TripId == ping.TripId
                     && a.Type == AlertType.Speeding
                     && a.Status == AlertStatus.Open
                     && a.CreatedAt >= DateTime.UtcNow.AddMinutes(-5),
                ct
            );

            if (duplicateAlerts.Any())
                return null;

            var alert = new Alert
            {
                TripId = ping.TripId,
                Type = AlertType.Speeding,
                Status = AlertStatus.Open,
                Message = $"Truck exceeded speed limit. Speed: {ping.SpeedKmh} km/h",
                Latitude = ping.Latitude,
                Longitude = ping.Longitude
            };

            await _unitOfWork.Alerts.AddAsync(alert, ct);
            await _unitOfWork.CompleteAsync(ct);

            await NotifyDispatchersAsync(alert, ct);

            var alertWithDetails = await _unitOfWork.Alerts
                .GetWithDetailsAsync(alert.Id, ct);

            if (alertWithDetails == null)
                throw new NotFoundException("Alert not found.");

            return alertWithDetails.ToAlertResponseDto();
        }

        // FR-21: Create an alert when a truck enters a restricted zone.
        public async Task<AlertResponseDto?> CheckRestrictedZoneAsync(LocationPing ping, CancellationToken ct = default)
        {
            var zones = await _unitOfWork.Zones.GetRestrictedZonesAsync(ct);

            var enteredRestrictedZone = zones.FirstOrDefault(z =>
                GeoHelper.IsWithinRadius(
                    ping.Latitude,
                    ping.Longitude,
                    z.Latitude,
                    z.Longitude,
                    z.RadiusMeters
                ));

            if (enteredRestrictedZone == null)
                return null;

            var duplicateAlerts = await _unitOfWork.Alerts.FindAsync(
                a => a.TripId == ping.TripId
                     && a.Type == AlertType.RestrictedZone
                     && a.Status == AlertStatus.Open
                     && a.CreatedAt >= DateTime.UtcNow.AddMinutes(-5),
                ct
            );

            if (duplicateAlerts.Any())
                return null;

            var alert = new Alert
            {
                TripId = ping.TripId,
                Type = AlertType.RestrictedZone,
                Status = AlertStatus.Open,
                Message = $"Truck entered restricted zone: {enteredRestrictedZone.Name}",
                Latitude = ping.Latitude,
                Longitude = ping.Longitude
            };

            await _unitOfWork.Alerts.AddAsync(alert, ct);
            await _unitOfWork.CompleteAsync(ct);

            await NotifyDispatchersAsync(alert, ct);

            var alertWithDetails = await _unitOfWork.Alerts
                .GetWithDetailsAsync(alert.Id, ct);

            if (alertWithDetails == null)
                throw new NotFoundException("Alert not found.");

            return alertWithDetails.ToAlertResponseDto();
        }

        // Retrieve alerts with optional filters.
        public async Task<List<AlertResponseDto>> GetAlertsAsync(
            string? tripReference = null,
            AlertType? type = null,
            AlertStatus? status = null,
            CancellationToken ct = default)
        {
            var normalizedRef = string.IsNullOrWhiteSpace(tripReference)
                ? null
                : tripReference.Trim();

            var alerts = await _unitOfWork.Alerts.GetAlertsWithDetailsAsync(
                normalizedRef,
                type,
                status,
                ct
            );

            return alerts
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => a.ToAlertResponseDto())
                .ToList();
        }

        // FR-22: Move an alert from Open to Acknowledged.
        public async Task<AlertResponseDto> AcknowledgeAlertAsync(
            int alertId,
            int handledById,
            CancellationToken ct = default)
        {
            var alert = await _unitOfWork.Alerts.GetByIdAsync(alertId, ct);

            if (alert == null)
                throw new NotFoundException("Alert not found.");

            if (alert.Status != AlertStatus.Open)
                throw new BadRequestException(
                    "Only open alerts can be acknowledged.");

            alert.Status = AlertStatus.Acknowledged;
            alert.HandledById = handledById;

            _unitOfWork.Alerts.Update(alert);
            await _unitOfWork.CompleteAsync(ct);

            var alertWithDetails = await _unitOfWork.Alerts
                .GetWithDetailsAsync(alertId, ct);

            if (alertWithDetails == null)
                throw new NotFoundException("Alert not found.");

            return alertWithDetails.ToAlertResponseDto();
        }

        // FR-22: Move an alert from Acknowledged to Resolved.
        public async Task<AlertResponseDto> ResolveAlertAsync(
            int alertId,
            int handledById,
            string resolutionNote,
            CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(resolutionNote))
                throw new BadRequestException(
                    "Resolution note is required.");

            var alert = await _unitOfWork.Alerts.GetByIdAsync(alertId, ct);

            if (alert == null)
                throw new NotFoundException("Alert not found.");

            if (alert.Status != AlertStatus.Acknowledged)
                throw new BadRequestException(
                    "Only acknowledged alerts can be resolved.");

            alert.Status = AlertStatus.Resolved;
            alert.HandledById = handledById;
            alert.ResolutionNote = resolutionNote.Trim();

            _unitOfWork.Alerts.Update(alert);
            await _unitOfWork.CompleteAsync(ct);


            await auditService.RecordAsync(
                userId: handledById,
                action: AuditAction.AlertResolved.ToString(),
                entityName: AuditEntity.Alert.ToString(),
                entityId: alert.Id.ToString(),
                details: $"TripId={alert.TripId}, Note={alert.ResolutionNote.Trim()}");

            var alertWithDetails = await _unitOfWork.Alerts
                .GetWithDetailsAsync(alertId, ct);

            if (alertWithDetails == null)
                throw new NotFoundException("Alert not found.");

            return alertWithDetails.ToAlertResponseDto();
        }

        private async Task NotifyDispatchersAsync(Alert alert, CancellationToken ct)
        {
            var alertPayload = new
            {
                alert.Id,
                alert.TripId,
                Type = alert.Type.ToString(),
                alert.Message,
                alert.Latitude,
                alert.Longitude,
                Status = alert.Status.ToString(),
                alert.CreatedAt
            };

            await _liveTrackingNotifier.BroadcastAlertAsync(alertPayload , ct);

            var recipients = (await _unitOfWork.Users.GetAllWithRolesAsync(ct))
            .Where(u => u.IsActive && (u.Role.Name == RoleType.Dispatcher || u.Role.Name == RoleType.Admin))
            .ToList();

            foreach (var recipient in recipients)
            {
                await _notificationService.CreateNotificationAsync(
                    recipient.Id,
                    "New Alert",
                    alert.Message,
                    ct: ct);
            }
        }
    }
}