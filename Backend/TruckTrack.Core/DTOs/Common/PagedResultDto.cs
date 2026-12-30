namespace TruckTrack.Core.DTOs.Common
{

    // Generic wrapper for paginated API responses.
    public record PagedResultDto<T>(
    List<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
)
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}
