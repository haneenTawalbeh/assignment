namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for updating an existing trip (FR-10).
    public record UpdateTripDto(
        string Reference,
        string? CustomerName,
        string? CustomerPhone,
        string? CustomerEmail,
        DateTime PlannedStart,
        DateTime ExpectedArrival,
        List<int> ZoneIds
    );
}
