using TruckTrack.Core.Exceptions;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    // Notifications (FR-12, FR-24). Every user only sees and changes their own notifications.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public class NotificationsController(INotificationService notificationService) : ControllerBase
    {
        // Get all notifications of the current user.
        [HttpGet]
        [ProducesResponseType(typeof(List<NotificationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<NotificationDto>>> GetMyNotifications(CancellationToken ct)
        {
            var notifications = await notificationService.GetByUserIdAsync(GetCurrentUserId(), ct);
            return Ok(notifications);
        }

        // Get only unread notifications of the current user.
        [HttpGet("unread")]
        [ProducesResponseType(typeof(List<NotificationDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<NotificationDto>>> GetMyUnreadNotifications(CancellationToken ct)
        {
            var notifications = await notificationService.GetUnreadByUserIdAsync(GetCurrentUserId(), ct);
            return Ok(notifications);
        }

        // Get the number of unread notifications (for the bell badge).
        [HttpGet("unread-count")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> GetUnreadCount(CancellationToken ct)
        {
            var count = await notificationService.GetUnreadCountByUserIdAsync(GetCurrentUserId(), ct);
            return Ok(count);
        }

        // Mark one notification as read.
        [HttpPut("{id:int}/read")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> MarkAsRead(int id, CancellationToken ct)
        {
            await notificationService.MarkAsReadAsync(id, GetCurrentUserId(), ct);
            return NoContent();
        }

        // Mark all notifications of the current user as read.
        [HttpPut("read-all")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken ct)
        {
            await notificationService.MarkAllAsReadAsync(GetCurrentUserId(), ct);
            return NoContent();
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