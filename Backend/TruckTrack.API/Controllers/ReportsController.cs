using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Services;
using TruckTrack.Infra.ExternalServices;

namespace TruckTrack.API.Controllers
{
    // Trip report export (FR-28). Admin and Dispatcher only.
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{nameof(RoleType.Admin)},{nameof(RoleType.Dispatcher)}")]
    public class ReportsController(IReportService reportService) : ControllerBase
    {
        // GET api/reports/trips/pdf?from=2026-12-01&to=2026-12-31
        [HttpGet("trips/pdf")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ExportTripsToPdf(
            [FromQuery, BindRequired] DateTime from,
            [FromQuery, BindRequired] DateTime to,
            CancellationToken ct = default)
        {
            var pdfBytes = await reportService.GenerateTripReportAsync(from, to, ct);

            var fileName = $"trip-report-{from:yyyyMMdd}-{to:yyyyMMdd}.pdf";
            return File(pdfBytes, "application/pdf", fileName);
        }

        // GET api/reports/trips/excel?from=2026-12-01&to=2026-12-31
        [HttpGet("trips/excel")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> ExportTripsToExcel(
            [FromQuery, BindRequired] DateTime from,
            [FromQuery, BindRequired] DateTime to,
            CancellationToken ct)
        {
            var bytes = await reportService.ExportTripsToExcelAsync(from, to, ct);

            var fileName = $"trip-report-{from:yyyyMMdd}-{to:yyyyMMdd}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}