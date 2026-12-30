using TruckTrack.Core.Entities;

namespace TruckTrack.Core.Repositories;

public interface IPasswordResetTokenRepository : IGenericRepository<PasswordResetToken>
{
    Task<PasswordResetToken?> GetByTokenHashAsync(string tokenHash, CancellationToken ct = default);
    Task InvalidateActiveTokensForUserAsync(int userId, DateTime revokedAt, CancellationToken ct = default);
}