namespace TruckTrack.Core.DTOs.Common
{

    // Standard query parameters for server-side pagination, searching, and sorting.
    public record QueryParamsDto(
        int PageNumber = 1,
        int PageSize = 10,
        bool SortDescending = false,
        string? Search = null,
        string? SortBy = null
        );
}
