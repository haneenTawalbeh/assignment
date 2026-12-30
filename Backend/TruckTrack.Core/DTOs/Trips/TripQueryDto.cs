using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs.Trips
{
    // Query DTO for searching, filtering, sorting, and paginating trips (FR-13).
    public record TripQueryDto(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        TripStatus? Status = null,
        int? CustomerId = null,
        int? DriverId = null,
        int? TruckId = null,
        DateTime? StartDate = null,
        DateTime? EndDate = null,
        TripSortBy? SortBy = null,
        bool SortDescending = false
    );
}
