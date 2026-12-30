using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Trips
{
    // Response DTO containing summary information for displaying trips in a list (FR-13).
    public record TripListDto(
        int Id,
        string Reference,
        string CustomerName,
        int? TruckId,
        int? DriverId,
        DateTime PlannedStart,
        DateTime ExpectedArrival,
        TripStatus Status
    );
}
