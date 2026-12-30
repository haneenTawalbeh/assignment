using System;
using System.Collections.Generic;
using System.Text;
using TruckTrack.Core.DTOs.Dashboard;

namespace TruckTrack.Core.Services
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetAdminDashboardAsync(CancellationToken ct = default);

        Task<DriverDashboardDto> GetDriverDashboardAsync(int driverId, CancellationToken ct = default);
    }
}
