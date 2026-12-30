namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for creating a new trip (FR-10).
    public record CreateTripDto(
        string Reference,
        int CustomerId,
        string? CustomerName,
        string? CustomerPhone,
        string? CustomerEmail,
        DateTime PlannedStart,
        DateTime ExpectedArrival,
        List<int> ZoneIds
    );
}
