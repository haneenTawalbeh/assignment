using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TruckTrack.Core.DTOs.Dashboard;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DashboardController(IDashboardService dashboardService) : ControllerBase
    {
        [HttpGet("admin")]
        [Authorize(Roles = "Admin,Dispatcher")]
        public async Task<ActionResult<DashboardDto>> GetAdminDashboard(CancellationToken ct)
        {
            var result = await dashboardService.GetAdminDashboardAsync(ct);
            return Ok(result);
        }

        [HttpGet("driver")]
        [Authorize(Roles = "Driver")]
        public async Task<ActionResult<DriverDashboardDto>> GetMyDriverDashboard(CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(userIdClaim, out var driverId))
                return Unauthorized();

            var result = await dashboardService.GetDriverDashboardAsync(driverId, ct);
            return Ok(result);
        }


    }
}
