using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTrack.Core.Enums
{
    public enum AuditAction
    {
        UserRoleChanged,
        UserDeactivated,
        UserActivated,

        TripCreated,
        TripAssigned,
        TripCancelled,

        AlertResolved,

        CustomerCreated,
        CustomerUpdated,
        CustomerDeleted,
        CustomerDeactivated,

        ZoneCreated,
        ZoneUpdated,
        ZoneDeleted
    }


}
