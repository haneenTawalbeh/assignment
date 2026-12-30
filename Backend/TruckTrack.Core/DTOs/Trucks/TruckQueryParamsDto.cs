using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.DTOs
{
    public record TruckQueryParamsDto(
    int PageNumber = 1,
    int PageSize = 10,
    string? Search = null,
    string? SortBy = null,
    bool SortDescending = false,
    TruckStatus? Status = null);

}
