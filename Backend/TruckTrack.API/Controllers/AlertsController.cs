using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs.Alerts;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Services;
using TruckTrack.Core.Exceptions;

namespace TruckTrack.API.Controllers
{
    // Alert management (FR-21, FR-22). Only dispatchers and admins can view and handle alerts.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dispatcher")]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class AlertsController(
        IAlertService alertService,
        IValidator<ResolveAlertDto> resolveValidator) : ControllerBase
    {
        // Get alerts, optionally filtered by trip, type and status.
        [HttpGet]
        [ProducesResponseType(typeof(List<AlertResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AlertResponseDto>>> GetAlerts(
            [FromQuery] string? tripReference,
            [FromQuery] AlertType? type,
            [FromQuery] AlertStatus? status,
            CancellationToken ct)
        {
            var alerts = await alertService.GetAlertsAsync(tripReference, type, status, ct);
            return Ok(alerts);
        }

        // Open -> Acknowledged.
        [HttpPut("{id:int}/acknowledge")]
        [ProducesResponseType(typeof(AlertResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AlertResponseDto>> AcknowledgeAlert(
            int id,
            CancellationToken ct)
        {
            var alert = await alertService.AcknowledgeAlertAsync(id, GetCurrentUserId(), ct);
            return Ok(alert);
        }

        // Acknowledged -> Resolved. A resolution note is required.
        [HttpPut("{id:int}/resolve")]
        [ProducesResponseType(typeof(AlertResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AlertResponseDto>> ResolveAlert(
            int id,
            [FromBody] ResolveAlertDto dto,
            CancellationToken ct)
        {
            await resolveValidator.ValidateAndThrowAsync(dto, ct);

            var alert = await alertService.ResolveAlertAsync(
                id, GetCurrentUserId(), dto.ResolutionNote, ct);
            return Ok(alert);
        }

        private int GetCurrentUserId()
        {
            var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdValue, out var userId))
            {
                throw new UnAuthorizedException("Invalid user ID in token.");
            }
            return userId;
        }
    }
}