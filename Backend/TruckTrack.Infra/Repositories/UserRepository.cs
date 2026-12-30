using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Enums;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class UserRepository(AppDbContext db) : GenericRepository<User>(db), IUserRepository
    {

        public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim();

            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => EF.Functions.ILike(u.Email, normalizedEmail), ct);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var normalizedEmail = email.Trim();

            return await _db.Users
                .AnyAsync(u => EF.Functions.ILike(u.Email, normalizedEmail), ct);
        }

        public async Task<User?> GetByIdWithRoleAsync(int id, CancellationToken ct = default)
        {
            return await _db.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id, ct);
        }

        public async Task<List<User>> GetAllWithRolesAsync(CancellationToken ct = default)
        {
            return await _db.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<List<User>> GetDriversAsync(CancellationToken ct = default)
        {
            return await _db.Users
                .Include(u => u.Role)
                .Where(u => u.Role.Name == RoleType.Driver && u.IsActive)
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<Role?> GetRoleByTypeAsync(RoleType roleType, CancellationToken ct = default)
        {
            return await _db.Roles
                .FirstOrDefaultAsync(r => r.Name == roleType, ct);
        }


        public async Task<PagedResultDto<User>> GetPagedUsersAsync(QueryParamsDto queryParams, CancellationToken ct = default)
        {
            var pageNumber = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
            var pageSize = queryParams.PageSize < 1 ? 10 : Math.Min(queryParams.PageSize, 100);

            var query = _db.Users
                .Include(u => u.Role)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var term = $"%{queryParams.Search.Trim()}%";
                query = query.Where(u =>
                    EF.Functions.ILike(u.FullName, term) ||
                    EF.Functions.ILike(u.Email, term));
            }

            var totalCount = await query.CountAsync(ct);

            query = queryParams.SortBy?.Trim().ToLowerInvariant() switch
            {
                "fullname" or "name" => queryParams.SortDescending
                    ? query.OrderByDescending(u => u.FullName).ThenBy(u => u.Id)
                    : query.OrderBy(u => u.FullName).ThenBy(u => u.Id),
                "email" => queryParams.SortDescending
                    ? query.OrderByDescending(u => u.Email).ThenBy(u => u.Id)
                    : query.OrderBy(u => u.Email).ThenBy(u => u.Id),
                "role" => queryParams.SortDescending
                    ? query.OrderByDescending(u => u.Role.Name).ThenBy(u => u.Id)
                    : query.OrderBy(u => u.Role.Name).ThenBy(u => u.Id),
                "isactive" => queryParams.SortDescending
                    ? query.OrderByDescending(u => u.IsActive).ThenBy(u => u.Id)
                    : query.OrderBy(u => u.IsActive).ThenBy(u => u.Id),
                _ => queryParams.SortDescending
                    ? query.OrderByDescending(u => u.Id)
                    : query.OrderBy(u => u.Id)
            };

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResultDto<User>(
                Items: items,
                TotalCount: totalCount,
                PageNumber: pageNumber,
                PageSize: pageSize
            );
        }
    }
}