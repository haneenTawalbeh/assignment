
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.DTOs;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class CustomerRepository(AppDbContext db)
        : GenericRepository<Customer>(db), ICustomerRepository
    {
        public async Task<Customer?> GetByIdWithZonesAsync(
            int id,
            bool track = false,
            CancellationToken ct = default)
        {
            IQueryable<Customer> customers = _db.Customers
                .Include(c => c.Zones);

            if (!track)
            {
                customers = customers.AsNoTracking();
            }

            return await customers.FirstOrDefaultAsync(
                c => c.Id == id,
                ct);
        }

        public async Task<PagedResultDto<Customer>> GetPagedAsync(
            CustomerQueryParamsDto queryParams,
            CancellationToken ct = default)
        {
            var page = queryParams.PageNumber < 1 ? 1 : queryParams.PageNumber;
            var pageSize = queryParams.PageSize < 1
                ? 10
                : Math.Clamp(queryParams.PageSize, 1, 50);

            var customers = _db.Customers.AsNoTracking();

            if (queryParams.IsActive.HasValue)
            {
                customers = customers.Where(
                    c => c.IsActive == queryParams.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var pattern = $"%{queryParams.Search.Trim()}%";

                customers = customers.Where(c =>
                    EF.Functions.ILike(c.Name, pattern) ||
                    EF.Functions.ILike(c.Email, pattern));
            }

            var totalCount = await customers.CountAsync(ct);

            customers = (queryParams.SortBy?.ToLower(), queryParams.SortDescending) switch
            {
                ("email", true) => customers.OrderByDescending(c => c.Email).ThenBy(c => c.Id),
                ("email", false) => customers.OrderBy(c => c.Email).ThenBy(c => c.Id),
                (_, true) => customers.OrderByDescending(c => c.Name).ThenBy(c => c.Id),
                _ => customers.OrderBy(c => c.Name).ThenBy(c => c.Id)
            };

            var items = await customers
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResultDto<Customer>(
                items, totalCount, page, pageSize);
        }

        public async Task<bool> HasTripsAsync(
            int customerId,
            CancellationToken ct = default)
        {
            return await _db.Trips
                .AsNoTracking()
                .AnyAsync(t => t.CustomerId == customerId, ct);
        }
    }
}