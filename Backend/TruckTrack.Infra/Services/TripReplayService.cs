using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs.Trips;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Services;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Services;

public class TripReplayService : ITripReplayService
{
    private readonly AppDbContext _db;

    public TripReplayService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<TripReplayResponseDto> GetReplayAsync(
        int tripId,
        CancellationToken cancellationToken = default)
    {
        var trip = await _db.Trips
            .AsNoTracking()
            .Where(t => t.Id == tripId)
            .Select(t => new { t.Id, t.Status })
            .FirstOrDefaultAsync(cancellationToken);

        if (trip is null)
            throw new NotFoundException($"Trip with id {tripId} was not found.");

        var statusStr = trip.Status.ToString();
        if (!string.Equals(statusStr, "Completed", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(statusStr, "Delivered", StringComparison.OrdinalIgnoreCase))
        {
            throw new BadRequestException("Replay is only available for completed trips.");
        }

        var rawPings = await _db.LocationPings
            .AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt)
            .Select(p => new TripReplayPointDto(
                p.Latitude,
                p.Longitude,
                p.RecordedAt,
                p.SpeedKmh))
            .ToListAsync(cancellationToken);

        var thinned = new List<TripReplayPointDto>(rawPings.Count);
        DateTime? lastKeptTime = null;
        var minGap = TimeSpan.FromSeconds(10);

        foreach (var ping in rawPings)
        {
            if (lastKeptTime is null || (ping.RecordedAt - lastKeptTime.Value) >= minGap)
            {
                thinned.Add(ping);
                lastKeptTime = ping.RecordedAt;
            }
        }

        var alerts = await _db.Alerts
            .AsNoTracking()
            .Where(a => a.TripId == tripId)
            .OrderBy(a => a.CreatedAt)
            .Select(a => new TripReplayAlertDto(
                a.Id,
                a.Type.ToString(),
                a.Message,
                a.Latitude,
                a.Longitude,
                a.CreatedAt))
            .ToListAsync(cancellationToken);

        return new TripReplayResponseDto(
            tripId,
            10,
            thinned.Count,
            thinned,
            alerts);
    }
}