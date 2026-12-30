using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    [Route("api/trips/{tripId:int}/stops")]
    [ApiController]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public class TripStopsController(
        ITripStopService tripStopService,
        ITripService tripService,
        IFileStorageService fileStorage) : ControllerBase
    {
        // Get the logged-in user's ID from the JWT claims.
        private int CurrentUserId =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
                ? id
                : throw new UnAuthorizedException("Invalid token.");

        // Drivers can only touch their own trips. GetMyTripByIdAsync throws 404 if the trip is not theirs.
        private async Task EnsureDriverOwnsTripAsync(int tripId, CancellationToken ct)
        {
            if (User.IsInRole("Driver"))
                await tripService.GetMyTripByIdAsync(tripId, CurrentUserId, ct);
        }

        // FR-14: Get the stops of a trip in order.
        [HttpGet]
        [Authorize(Roles = "Admin,Dispatcher,Driver")]
        [ProducesResponseType(typeof(List<TripStopDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<TripStopDto>>> GetStops(int tripId, CancellationToken ct)
        {
            await EnsureDriverOwnsTripAsync(tripId, ct);
            return Ok(await tripStopService.GetTripStopsAsync(tripId, ct));
        }

        // FR-14: Get one stop of a trip.
        [HttpGet("{stopId:int}")]
        [Authorize(Roles = "Admin,Dispatcher,Driver")]
        [ProducesResponseType(typeof(TripStopDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripStopDto>> GetStopById(int tripId, int stopId, CancellationToken ct)
        {
            await EnsureDriverOwnsTripAsync(tripId, ct);
            return Ok(await tripStopService.GetTripStopByIdAsync(tripId, stopId, ct));
        }

        // FR-10: Reorder the stops (only while the trip is Planned).
        [HttpPut("reorder")]
        [Authorize(Roles = "Admin,Dispatcher")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ReorderStops(
            int tripId, [FromBody] ReorderStopsDto dto, CancellationToken ct)
        {
            await tripStopService.ReorderStopsAsync(tripId, dto.StopIds, ct);
            return NoContent();
        }

        // FR-19: Mark a trip stop as arrived.
        [HttpPost("{stopId:int}/arrive")]
        [Authorize(Roles = "Driver")]
        [ProducesResponseType(typeof(TripStopDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<TripStopDto>> MarkStopArrived(
            int tripId, int stopId, CancellationToken ct)
        {
            await EnsureDriverOwnsTripAsync(tripId, ct);

            var stop = await tripStopService.MarkStopArrivedAsync(
                tripId, stopId, ct);

            return Ok(stop);
        }

        // FR-20: Record proof of delivery (receiver name + photo) at a Delivery stop.
        // The controller only turns IFormFile into a Stream; file validation lives in IFileStorageService.
        [HttpPost("{stopId:int}/proof-of-delivery")]
        [Authorize(Roles = "Driver")]
        [RequestSizeLimit(6 * 1024 * 1024)] // 5 MB photo + form overhead
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(TripStopDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<TripStopDto>> SubmitProofOfDelivery(
            int tripId, int stopId, [FromForm] ProofOfDeliveryForm form, CancellationToken ct)
        {
            var photo = form.Photo
                ?? throw new BadRequestException("Proof of delivery photo is required.");

            // Ownership BEFORE saving, so we never store photos for trips that are not the driver's.
            await EnsureDriverOwnsTripAsync(tripId, ct);

            var dto = new ProofOfDeliveryDto(stopId, form.ReceiverName ?? string.Empty);

            await using var stream = photo.OpenReadStream();
            var photoUrl = await fileStorage.SaveFileAsync(
                stream, photo.FileName, photo.Length, "pod", ct); // throws InvalidFileException -> 400

            try
            {
                var stop = await tripStopService.SubmitProofOfDeliveryAsync(
                    tripId, CurrentUserId, dto, photoUrl, ct);
                return Ok(stop);
            }
            catch
            {
                // The service rejected the request, so delete the photo we just saved.
                await fileStorage.DeleteFileAsync(photoUrl, ct);
                throw;
            }
        }
    }

    // Form model for the proof of delivery request (multipart/form-data).
    public class ProofOfDeliveryForm
    {
        public string? ReceiverName { get; set; }
        public IFormFile? Photo { get; set; }
    }
}