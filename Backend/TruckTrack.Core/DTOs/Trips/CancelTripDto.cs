namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for cancelling a trip with a specified reason.
    public record CancelTripDto(
        string CancelReason
    );
}
