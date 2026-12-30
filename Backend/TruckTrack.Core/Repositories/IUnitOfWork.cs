namespace TruckTrack.Core.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IAlertRepository Alerts { get; }
        ICustomerRepository Customers { get; }
        ILocationPingRepository LocationPings { get; }
        INotificationRepository Notifications { get; }
        IRoleRepository Roles { get; }
        ITripRepository Trips { get; }
        ITripStopRepository TripStops { get; }
        ITruckRepository Trucks { get; }
        IUserRepository Users { get; }
        IPasswordResetTokenRepository PasswordResetTokens { get; }
        IZoneRepository Zones { get; }
        IAuditRepository AuditLogs { get; }

        Task<int> CompleteAsync(CancellationToken ct = default);
        Task BeginTransactionAsync(CancellationToken ct = default);
        Task CommitTransactionAsync(CancellationToken ct = default);
        Task RollbackTransactionAsync(CancellationToken ct = default);
    }
}