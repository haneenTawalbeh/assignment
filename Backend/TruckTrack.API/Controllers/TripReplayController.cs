using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers;

[ApiController]
[Route("api/trips/{tripId:int}/replay")]
[Authorize(Roles = "Admin,Dispatcher")]
public class TripReplayController : ControllerBase
{
    private readonly ITripReplayService _replayService;

    public TripReplayController(ITripReplayService replayService)
    {
        _replayService = replayService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTripReplay(int tripId, CancellationToken cancellationToken)
    {
        var result = await _replayService.GetReplayAsync(tripId, cancellationToken);
        return Ok(result);
    }
}