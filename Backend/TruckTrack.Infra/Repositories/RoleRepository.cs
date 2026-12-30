
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class RoleRepository(AppDbContext db)
        : GenericRepository<Role>(db), IRoleRepository
    {
        public async Task<Role?> GetByNameAsync(
            string roleName,
            CancellationToken ct = default)
        {
            if (!Enum.TryParse<RoleType>(
                roleName,
                ignoreCase: true,
                out var parsedRole))
            {
                return null;
            }

            return await _db.Roles
                .FirstOrDefaultAsync(
                    r => r.Name == parsedRole,
                    ct);
        }
    }
}