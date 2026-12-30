using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TruckTrack.Core.DTOs.Reports;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Helpers;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services;

public class ReportService(IUnitOfWork unitOfWork) : IReportService
{
    private const string UtcDateFormat = "yyyy-MM-dd HH:mm";
    private const double EarthRadiusKm = 6371.0;

    static ReportService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    // Builds the report rows: one row per trip planned between from and to (both days included).
    public async Task<List<TripReportRowDto>> GetTripReportAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        if (from.Date > to.Date)
            throw new BadRequestException("The start date must be before or equal to the end date.");

        var fromUtc = DayStartUtc(from);
        var toUtcExclusive = DayStartUtc(to).AddDays(1);

        var trips = await unitOfWork.Trips.GetTripsForReportAsync(fromUtc, toUtcExclusive, ct) ?? [];
        var tripList = trips.ToList();
        if (tripList.Count == 0) return [];

        // Load the pings of all trips in one query, then group them by trip.
        var tripIds = tripList.Select(t => (int)t.Id).ToList();
        var pings = await unitOfWork.LocationPings.GetRoutePointsByTripIdsAsync(tripIds, ct) ?? [];
        var pingsByTrip = pings
            .GroupBy(p => (int)p.TripId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderBy(p => p.RecordedAt).ThenBy(p => p.Id).ToList());

        return tripList.Select(t =>
        {
            var tripId = (int)t.Id;
            var route = pingsByTrip.TryGetValue(tripId, out var list) ? list : [];
            var distanceKm = CalculateTotalDistanceKm(route);
            var alertsCount = ((IEnumerable<dynamic>?)t.Alerts)?.Count() ?? 0;

            return new TripReportRowDto(
                (string)t.Reference,
                (string)t.CustomerName,
                (string?)t.Truck?.PlateNumber ?? "-",
                (string?)t.Driver?.FullName ?? "-",
                (DateTime)t.PlannedStart,
                (DateTime)t.ExpectedArrival,
                (DateTime?)t.StartedAt,
                (DateTime?)t.DeliveredAt,
                distanceKm,
                alertsCount,
                t.Status.ToString() ?? "-");
        }).ToList();
    }

    // 1) Builds the .xlsx file with ClosedXML.
    public async Task<byte[]> ExportTripsToExcelAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        var rows = await GetTripReportAsync(from, to, ct);

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("Trip Report");

        // Title and date range
        ws.Cell(1, 1).Value = "TruckTrack - Trip Report";
        ws.Cell(1, 1).Style.Font.Bold = true;
        ws.Cell(1, 1).Style.Font.FontSize = 14;
        ws.Cell(2, 1).Value = $"From {from:yyyy-MM-dd} to {to:yyyy-MM-dd} (times are in UTC)";
        ws.Cell(2, 1).Style.Font.Italic = true;

        // Header row
        string[] headers =
        [
            "Reference", "Customer", "Truck", "Driver",
            "Planned Start", "Expected Arrival", "Started At", "Delivered At",
            "Distance (km)", "Alerts", "Status"
        ];

        const int headerRow = 4;
        for (int c = 0; c < headers.Length; c++)
            ws.Cell(headerRow, c + 1).Value = headers[c];

        var header = ws.Range(headerRow, 1, headerRow, headers.Length);
        header.Style.Font.Bold = true;
        header.Style.Font.FontColor = XLColor.White;
        header.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E78");
        header.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        // Data rows
        int r = headerRow + 1;
        foreach (var row in rows)
        {
            ws.Cell(r, 1).Value = row.Reference;
            ws.Cell(r, 2).Value = row.CustomerName;
            ws.Cell(r, 3).Value = row.TruckPlate;
            ws.Cell(r, 4).Value = row.DriverName;
            ws.Cell(r, 5).Value = ToExcelDateTime(row.PlannedStart);
            ws.Cell(r, 6).Value = ToExcelDateTime(row.ExpectedArrival);

            if (row.StartedAt.HasValue)
                ws.Cell(r, 7).Value = ToExcelDateTime(row.StartedAt.Value);
            else
                ws.Cell(r, 7).Value = "-";

            if (row.DeliveredAt.HasValue)
                ws.Cell(r, 8).Value = ToExcelDateTime(row.DeliveredAt.Value);
            else
                ws.Cell(r, 8).Value = "-";

            ws.Cell(r, 9).Value = row.DistanceKm;
            ws.Cell(r, 10).Value = row.AlertsCount;
            ws.Cell(r, 11).Value = row.Status;
            r++;
        }

        int lastDataRow = r - 1;

        // Formats
        ws.Range(headerRow + 1, 5, Math.Max(lastDataRow, headerRow + 1), 8)
            .Style.DateFormat.Format = "yyyy-mm-dd hh:mm";
        ws.Range(headerRow + 1, 9, Math.Max(lastDataRow, headerRow + 1), 9)
            .Style.NumberFormat.Format = "0.00";
        ws.Range(headerRow + 1, 5, Math.Max(lastDataRow, headerRow + 1), 8)
            .Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

        if (rows.Count > 0)
        {
            var table = ws.Range(headerRow, 1, lastDataRow, headers.Length);
            table.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            table.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            table.SetAutoFilter();

            // Totals row
            int totalRow = lastDataRow + 1;
            ws.Cell(totalRow, 1).Value = $"Total ({rows.Count} trips)";
            ws.Cell(totalRow, 9).Value = Math.Round(rows.Sum(x => x.DistanceKm), 2);
            ws.Cell(totalRow, 9).Style.NumberFormat.Format = "0.00";
            ws.Cell(totalRow, 10).Value = rows.Sum(x => x.AlertsCount);
            ws.Range(totalRow, 1, totalRow, headers.Length).Style.Font.Bold = true;
            ws.Range(totalRow, 1, totalRow, headers.Length).Style.Fill.BackgroundColor =
                XLColor.FromHtml("#DDEBF7");
        }
        else
        {
            ws.Cell(headerRow + 1, 1).Value = "No trips found in this date range.";
            ws.Cell(headerRow + 1, 1).Style.Font.Italic = true;
        }

        ws.SheetView.FreezeRows(headerRow);
        ws.Columns(1, headers.Length).AdjustToContents(headerRow, Math.Max(lastDataRow + 1, headerRow + 1));
        ws.Column(1).Width = Math.Max(ws.Column(1).Width, 16);

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    // 2) Builds the .pdf file with QuestPDF.
    public async Task<byte[]> GenerateTripReportAsync(
        DateTime from, DateTime to, CancellationToken ct = default)
    {
        var rows = await GetTripReportAsync(from, to, ct);

        var tripRows = rows.Select(row => new
        {
            row.Reference,
            row.CustomerName,
            TruckPlate = string.IsNullOrWhiteSpace(row.TruckPlate) || row.TruckPlate == "-" ? "N/A" : row.TruckPlate,
            DriverName = string.IsNullOrWhiteSpace(row.DriverName) || row.DriverName == "-" ? "N/A" : row.DriverName,
            PlannedStart = FormatUtc(row.PlannedStart),
            ExpectedArrival = FormatUtc(row.ExpectedArrival),
            StartedAt = FormatNullableUtc(row.StartedAt),
            DeliveredAt = FormatNullableUtc(row.DeliveredAt),
            row.DistanceKm,
            row.AlertsCount,
            Status = string.IsNullOrWhiteSpace(row.Status) || row.Status == "-" ? "N/A" : row.Status
        }).ToList();

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(25);
                page.DefaultTextStyle(x => x.FontSize(9));

                page.Header().Column(headerCol =>
                {
                    headerCol.Item()
                        .Text("TruckTrack - Trip Report")
                        .FontSize(18)
                        .Bold()
                        .FontColor(Colors.Blue.Darken2);

                    headerCol.Item().PaddingTop(2)
                        .Text($"Period: {from:yyyy-MM-dd} to {to:yyyy-MM-dd} (UTC)")
                        .FontSize(10)
                        .FontColor(Colors.Grey.Darken1);
                });

                page.Content().PaddingVertical(12).Column(col =>
                {
                    col.Spacing(10);

                    if (tripRows.Count == 0)
                    {
                        col.Item().Text("No trips found in the selected date range.")
                            .Italic()
                            .FontColor(Colors.Grey.Darken1);
                        return;
                    }

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.1f); // Reference
                            columns.RelativeColumn(1.4f); // Customer
                            columns.RelativeColumn(1.0f); // Truck
                            columns.RelativeColumn(1.2f); // Driver
                            columns.RelativeColumn(1.3f); // Planned Start
                            columns.RelativeColumn(1.3f); // Expected Arrival
                            columns.RelativeColumn(1.3f); // Started At
                            columns.RelativeColumn(1.3f); // Delivered At
                            columns.RelativeColumn(0.9f); // Distance
                            columns.RelativeColumn(0.7f); // Alerts
                            columns.RelativeColumn(0.9f); // Status
                        });

                        table.Header(header =>
                        {
                            string[] headers =
                            [
                                "Reference", "Customer", "Truck", "Driver",
                                "Planned Start", "Expected Arrival", "Started At", "Delivered At",
                                "Distance (km)", "Alerts", "Status"
                            ];

                            foreach (var title in headers)
                            {
                                header.Cell()
                                    .Background(Colors.Blue.Darken2)
                                    .Padding(5)
                                    .Text(title)
                                    .Bold()
                                    .FontColor(Colors.White);
                            }
                        });

                        foreach (var row in tripRows)
                        {
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.Reference);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.CustomerName);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.TruckPlate);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.DriverName);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.PlannedStart);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.ExpectedArrival);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.StartedAt);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.DeliveredAt);
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text($"{row.DistanceKm:F2}");
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.AlertsCount.ToString());
                            table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(row.Status);
                        }
                    });

                    var totalDistance = Math.Round(tripRows.Sum(x => x.DistanceKm), 2);
                    var totalAlerts = tripRows.Sum(x => x.AlertsCount);

                    col.Item().PaddingTop(6)
                        .Text($"Total Trips: {tripRows.Count} | Total Distance (Haversine): {totalDistance:F2} km | Total Alerts: {totalAlerts}")
                        .Bold();
                });

                page.Footer()
                    .AlignCenter()
                    .Text(text =>
                    {
                        text.DefaultTextStyle(x => x.FontSize(9).FontColor(Colors.Grey.Darken1));
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
            });
        });

        return document.GeneratePdf();
    }

    private static DateTime DayStartUtc(DateTime d) =>
        DateTime.SpecifyKind(d.Date, DateTimeKind.Utc);

    private static DateTime ToExcelDateTime(DateTime dateTime) =>
        DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified);

    private static double CalculateTotalDistanceKm(IReadOnlyList<dynamic> orderedPings)
    {
        if (orderedPings.Count < 2)
            return 0.0;

        double meters = 0.0;

        for (int i = 1; i < orderedPings.Count; i++)
        {
            double lat1 = orderedPings[i - 1].Latitude;
            double lon1 = orderedPings[i - 1].Longitude;
            double lat2 = orderedPings[i].Latitude;
            double lon2 = orderedPings[i].Longitude;

            meters += GeoHelper.CalculateDistanceMeters(lat1, lon1, lat2, lon2);
        }

        return Math.Round(meters / 1000.0, 2);
    }

    private static DateTime EnsureUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
    };

    private static string FormatUtc(DateTime value) =>
        $"{EnsureUtc(value).ToString(UtcDateFormat)} UTC";

    private static string FormatNullableUtc(DateTime? value) =>
        value.HasValue ? FormatUtc(value.Value) : "N/A";
}