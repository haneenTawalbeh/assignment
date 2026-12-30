using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
        Task<User?> GetByIdWithRoleAsync(int id, CancellationToken ct = default);
        Task<List<User>> GetAllWithRolesAsync(CancellationToken ct = default);
        Task<PagedResultDto<User>> GetPagedUsersAsync(QueryParamsDto queryParams, CancellationToken ct = default);
        Task<List<User>> GetDriversAsync(CancellationToken ct = default);
        Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
        Task<Role?> GetRoleByTypeAsync(RoleType roleType, CancellationToken ct = default);
    }
}