
using System.Threading;
using System.Threading.Tasks;
using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories
{
    public interface IRoleRepository : IGenericRepository<Role>
    {
        Task<Role?> GetByNameAsync(
            string roleName,
            CancellationToken ct = default);
    }
}