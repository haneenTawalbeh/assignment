using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs.Public;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class PublicTrackingController(ITripService tripService) : ControllerBase
    {
        [HttpGet("{token}")]
        [ProducesResponseType(typeof(PublicTripTrackingDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PublicTripTrackingDto>> GetByToken(
            string token,
            CancellationToken ct)
        {
            var tracking = await tripService.GetPublicTrackingAsync(token, ct);
            return Ok(tracking);
        }
    }
}
