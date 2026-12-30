using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Services;
using TruckTrack.Core.Exceptions;

namespace TruckTrack.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Dispatcher")]
    public class TrucksController(
    ITruckService truckService,
    IFileStorageService fileStorage) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<PagedResultDto<TruckDto>>> GetPagedTrucks(
            [FromQuery] TruckQueryParamsDto queryParams,
            CancellationToken ct)
        {
            var result = await truckService.GetPagedAsync(queryParams, ct);
            return Ok(result);
        }


        [HttpGet("{id:int}")]
        public async Task<ActionResult<TruckDto>> GetTruckById(
            int id,
            CancellationToken ct)
        {
            var result = await truckService.GetByIdAsync(id, ct);
            return Ok(result);
        }

        // Trucks that can be assigned to a trip (dropdown).

        [HttpGet("available")]
        public async Task<ActionResult<List<TruckDto>>> GetAvailableTrucks(
            CancellationToken ct)
        {
            var result = await truckService.GetAvailableAsync(ct);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TruckDto>> CreateTruck(
            [FromBody] CreateTruckDto dto,
            CancellationToken ct)
        {
            var created = await truckService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetTruckById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<TruckDto>> UpdateTruck(
            int id,
            [FromBody] UpdateTruckDto dto,
            CancellationToken ct)
        {
            var updated = await truckService.UpdateAsync(id, dto, ct);
            return Ok(updated);
        }

        [HttpPatch("{id:int}/photo")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<TruckDto>> UploadTruckPhoto(
            int id,
            [FromForm] TruckPhotoForm form,
            CancellationToken ct)
        {
            var photo = form.File
                ?? throw new BadRequestException("Truck photo is required.");

            var existingTruck = await truckService.GetByIdAsync(id, ct);
            var oldPhotoUrl = existingTruck.PhotoUrl;

            await using var stream = photo.OpenReadStream();

            var newPhotoUrl = await fileStorage.SaveFileAsync(
                stream,
                photo.FileName,
                photo.Length,
                "trucks",
                ct);

            try
            {
                var updated = await truckService.UpdatePhotoAsync(id, newPhotoUrl, ct);

                await fileStorage.DeleteFileAsync(oldPhotoUrl, ct);

                return Ok(updated);
            }
            catch
            {
                await fileStorage.DeleteFileAsync(newPhotoUrl, ct);
                throw;
            }
        }

        [HttpDelete("{id:int}/photo")]
        public async Task<ActionResult<TruckDto>> DeleteTruckPhoto(
            int id,
            CancellationToken ct)
        {
            var existingTruck = await truckService.GetByIdAsync(id, ct);
            var oldPhotoUrl = existingTruck.PhotoUrl;

            var updated = await truckService.UpdatePhotoAsync(id, null, ct);

            await fileStorage.DeleteFileAsync(oldPhotoUrl, ct);

            return Ok(updated);
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTruck(
            int id,
            CancellationToken ct)
        {
            await truckService.DeleteAsync(id, ct);
            return NoContent();
        }

        [HttpPatch("{id:int}/toggle-status")]
        public async Task<ActionResult<TruckDto>> ToggleTruckStatus(
            int id,
            CancellationToken ct)
        {
            var updated = await truckService.UpdateStatusAsync(id, ct);
            return Ok(updated);
        }
    }
}

public class TruckPhotoForm
{
    public IFormFile? File { get; set; }
}