using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.API.Extensions;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    // Trip management (FR-10 to FR-15). Dispatchers and admins plan and manage trips,
    // drivers see and start only their own trips.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class TripsController(ITripService tripService ,IReportService reportService) : ControllerBase
    {
        // Get the logged-in user's ID from the JWT claims.
        private int CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                ? id
                : throw new UnAuthorizedException("Invalid token.");

        // FR-13: Get trips with pagination, search and filters.
        [HttpGet]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(PagedResultDto<TripListDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<TripListDto>>> GetTrips(
            [FromQuery] TripQueryDto query,
            CancellationToken ct)
        {
            var trips = await tripService.GetTripsAsync(query, ct);
            return Ok(trips);
        }

        // FR-14: Get trip details.
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripResponseDto>> GetById(
            int id,
            CancellationToken ct)
        {
            var trip = await tripService.GetTripByIdAsync(id, ct);
            return Ok(trip);
        }

        // FR-10: Create a new trip.
        [HttpPost]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripResponseDto>> Create(
            [FromBody] CreateTripDto dto,
            CancellationToken ct)
        {
            var trip = await tripService.CreateTripAsync(dto, User.GetRequiredUserId(), ct);
            return CreatedAtAction(nameof(GetById), new { id = trip.Id }, trip);
        }

        // FR-10: Update a trip (only while Planned).
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripResponseDto>> Update(
            int id,
            [FromBody] UpdateTripDto dto,
            CancellationToken ct)
        {
            var trip = await tripService.UpdateTripAsync(id, dto, ct);
            return Ok(trip);
        }


        // FR-11: Assign a truck and driver to a trip.
        [HttpPost("{id:int}/assign")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripResponseDto>> Assign(
            int id,
            [FromBody] AssignTripDto dto,
            CancellationToken ct)
        {
            var trip = await tripService.AssignTripAsync(id, dto, User.GetRequiredUserId(), ct);
            return Ok(trip);
        }

        // FR-12: Dispatch a trip and notify the driver.
        [HttpPost("{id:int}/dispatch")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripResponseDto>> Dispatch(
            int id,
            CancellationToken ct)
        {
            var trip = await tripService.DispatchTripAsync(id, ct);
            return Ok(trip);
        }

        // Complete a Delivered trip.
        [HttpPost("{id:int}/complete")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripResponseDto>> Complete(
            int id,
            CancellationToken ct)
        {
            var trip = await tripService.CompleteTripAsync(id, ct);
            return Ok(trip);
        }

        // Cancel a trip (reason is required).
        [HttpPost("{id:int}/cancel")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripResponseDto>> Cancel(
            int id,
            [FromBody] CancelTripDto dto,
            CancellationToken ct)
        {
            var trip = await tripService.CancelTripAsync(id, dto, User.GetRequiredUserId(), ct);
            return Ok(trip);
        }

        // FR-15: Get the logged-in driver's own trips.
        [HttpGet("my")]
        [Authorize(Roles = "Driver")]
        [ProducesResponseType(typeof(PagedResultDto<TripListDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResultDto<TripListDto>>> GetMyTrips(
             [FromQuery] TripQueryDto query,
             CancellationToken ct)
        {
            var trips = await tripService.GetMyTripsAsync(CurrentUserId, query, ct);
            return Ok(trips);
        }

        // Get one trip belonging to the logged-in driver.
        [HttpGet("my/{id:int}")]
        [Authorize(Roles = "Driver")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripResponseDto>> GetMyTripById(
            int id,
            CancellationToken ct)
        {
            var trip = await tripService.GetMyTripByIdAsync(id, CurrentUserId, ct);
            return Ok(trip);
        }

        // FR-15: Start a Dispatched trip (status becomes InTransit).
        [HttpPost("{id:int}/start")]
        [Authorize(Roles = "Driver")]
        [ProducesResponseType(typeof(TripResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripResponseDto>> Start(
             int id,
             CancellationToken ct)
        {
            var trip = await tripService.StartTripAsync(id, CurrentUserId, ct);
            return Ok(trip);
        }

        // FR-28: Export trip report PDF for a date range.
        [HttpGet("report")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetTripReport(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to,
            CancellationToken ct)
        {
            var pdfBytes = await reportService.GenerateTripReportAsync(from, to, ct);
            var fileName = $"trip-report-{from:yyyyMMdd}-{to:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }
    }
}
