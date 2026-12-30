namespace TruckTrack.Core.DTOs.Trips
{
    // Request DTO for reordering the stops of a Planned trip. StopIds are listed in the new order.
    public record ReorderStopsDto(List<int> StopIds);
}
