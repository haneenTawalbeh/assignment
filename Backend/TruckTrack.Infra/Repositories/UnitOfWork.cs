using Microsoft.EntityFrameworkCore.Storage;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories
{
    public class UnitOfWork(
        AppDbContext db,
        IAlertRepository alerts,
        ICustomerRepository customers,
        ILocationPingRepository locationPings,
        INotificationRepository notifications,
        IRoleRepository roles,
        ITripRepository trips,
        ITripStopRepository tripStops,
        ITruckRepository trucks,
        IUserRepository users,
        IPasswordResetTokenRepository passwordResetTokens,
        IZoneRepository zones,
        IAuditRepository audits
    ) : IUnitOfWork
    {
        private readonly AppDbContext _db = db;
        private IDbContextTransaction? _transaction;

        public IAlertRepository Alerts { get; } = alerts;
        public ICustomerRepository Customers { get; } = customers;
        public ILocationPingRepository LocationPings { get; } = locationPings;
        public INotificationRepository Notifications { get; } = notifications;
        public IRoleRepository Roles { get; } = roles;
        public ITripRepository Trips { get; } = trips;
        public ITripStopRepository TripStops { get; } = tripStops;
        public ITruckRepository Trucks { get; } = trucks;
        public IUserRepository Users { get; } = users;
        public IPasswordResetTokenRepository PasswordResetTokens { get; } = passwordResetTokens;
        public IZoneRepository Zones { get; } = zones;
        public IAuditRepository AuditLogs { get; } = audits;

        public async Task<int> CompleteAsync(CancellationToken ct = default)
        {
            return await _db.SaveChangesAsync(ct);
        }

        public async Task BeginTransactionAsync(CancellationToken ct = default)
        {
            _transaction = await _db.Database.BeginTransactionAsync(ct);
        }

        public async Task CommitTransactionAsync(CancellationToken ct = default)
        {
            if (_transaction == null) return;

            try
            {
                await _transaction.CommitAsync(ct);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task RollbackTransactionAsync(CancellationToken ct = default)
        {
            if (_transaction == null) return;

            try
            {
                await _transaction.RollbackAsync(ct);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _db.Dispose();
        }
    }
}