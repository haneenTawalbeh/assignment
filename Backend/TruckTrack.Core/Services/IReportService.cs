using TruckTrack.Core.DTOs.Reports;

namespace TruckTrack.Core.Services
{
    public interface IReportService
    {
        // Builds the report rows for trips between from and to (both days included).
        Task<List<TripReportRowDto>> GetTripReportAsync(
            DateTime from,
            DateTime to,
            CancellationToken ct = default);

        // Exports the trip report as a PDF (.pdf) file for the given date range.
        Task<byte[]> GenerateTripReportAsync(
            DateTime from,
            DateTime to,
            CancellationToken ct = default);

        // Exports the trip report as an Excel (.xlsx) file for the given date range.
        Task<byte[]> ExportTripsToExcelAsync(
            DateTime from,
            DateTime to,
            CancellationToken ct = default);
    }
}