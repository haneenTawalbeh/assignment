using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Services;
using TruckTrack.API.Extensions;

namespace TruckTrack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Dispatcher)}")]
public class ZonesController(IZoneService zoneService) : ControllerBase
{
    // FR-09: Get paginated, filtered, sorted, and searched zones
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ZoneDto>>> GetZones(
        [FromQuery] ZoneQueryParamsDto queryParams,
        CancellationToken ct)
    {
        var result = await zoneService.GetZonesAsync(queryParams, ct);
        return Ok(result);
    }

    // FR-08: Get a single zone by ID
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ZoneDto>> GetById(int id, CancellationToken ct)
    {
        var zone = await zoneService.GetByIdAsync(id, ct);
        return Ok(zone);
    }

    // FR-08 / FR-09: Get zones by type (Delivery, Warehouse, Restricted)
    [HttpGet("by-type/{type}")]
    public async Task<ActionResult<List<ZoneDto>>> GetByType(
        ZoneType type,
        CancellationToken ct)
    {
        var zones = await zoneService.GetByTypeAsync(type, ct);
        return Ok(zones);
    }

    // FR-08 / FR-09: Get delivery zones belonging to a specific customer
    [HttpGet("by-customer/{customerId:int}")]
    public async Task<ActionResult<List<ZoneDto>>> GetByCustomerId(
        int customerId,
        CancellationToken ct)
    {
        var zones = await zoneService.GetByCustomerIdAsync(customerId, ct);
        return Ok(zones);
    }

    // FR-08: Create a new zone
    [HttpPost]
    public async Task<ActionResult<ZoneDto>> Create(
        [FromBody] CreateZoneDto dto,
        CancellationToken ct)
    {
        var created = await zoneService.CreateAsync(dto, User.GetRequiredUserId(), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // FR-08: Update an existing zone
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ZoneDto>> Update(
        int id,
        [FromBody] UpdateZoneDto dto,
        CancellationToken ct)
    {
        var updated = await zoneService.UpdateAsync(id, dto, User.GetRequiredUserId(), ct);
        return Ok(updated);
    }

    // FR-08: Delete a zone (returns 409 Conflict via exception middleware if in use by trips)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await zoneService.DeleteAsync(id, User.GetRequiredUserId(), ct);
        return NoContent();
    }

    // Helper endpoint to check if a coordinate point lies within a zone's radius (Haversine)
    [HttpGet("check-point")]
    public ActionResult<bool> IsPointInsideZone(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double zoneLat,
        [FromQuery] double zoneLon,
        [FromQuery] double radiusMeters)
    {
        var inside = zoneService.IsPointInsideZone(
            latitude,
            longitude,
            zoneLat,
            zoneLon,
            radiusMeters);

        return Ok(inside);
    }
}