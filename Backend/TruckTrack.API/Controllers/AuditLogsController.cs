using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs.Audit;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Services;

namespace TruckTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AuditLogsController(IAuditService auditService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(PagedResultDto<AuditLogDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<PagedResultDto<AuditLogDto>>> GetAuditLogs(
            [FromQuery] AuditLogQueryDto query,
            CancellationToken ct)
        {
            var result = await auditService.GetAuditLogsAsync(query, ct);
            return Ok(result);
        }
    }
}