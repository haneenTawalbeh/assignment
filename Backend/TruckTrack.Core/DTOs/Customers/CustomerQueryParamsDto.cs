using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.DTOs
{

    public record CustomerQueryParamsDto(
        int PageNumber = 1,
        int PageSize = 10,
        string? Search = null,
        string? SortBy = null,
        bool SortDescending = false,
        bool? IsActive = null);
}
