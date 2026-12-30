namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for submitting proof of delivery details (FR-20).
    public record ProofOfDeliveryDto(
        int TripStopId,
        string ReceiverName
    );
}
