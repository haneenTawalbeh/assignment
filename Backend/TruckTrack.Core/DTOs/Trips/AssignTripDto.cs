namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for assigning a truck and driver to a trip (FR-11).
    public record AssignTripDto(
        int TruckId,
        int DriverId
    );
}
