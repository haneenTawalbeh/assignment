using Microsoft.EntityFrameworkCore;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Repositories;
using TruckTrack.Infra.Data;

namespace TruckTrack.Infra.Repositories;

public class PasswordResetTokenRepository(AppDbContext db)
    : GenericRepository<PasswordResetToken>(db), IPasswordResetTokenRepository
{
    public Task<PasswordResetToken?> GetByTokenHashAsync(
        string tokenHash,
        CancellationToken ct = default)
    {
        return _db.PasswordResetTokens
            .Include(t => t.User)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);
    }

    public async Task InvalidateActiveTokensForUserAsync(
    int userId,
    DateTime revokedAt,
    CancellationToken ct = default)
    {
        var utcRevokedAt = revokedAt.Kind == DateTimeKind.Utc
            ? revokedAt
            : DateTime.SpecifyKind(revokedAt, DateTimeKind.Utc);

        var activeTokens = await _db.PasswordResetTokens
            .Where(t => t.UserId == userId
                        && t.UsedAt == null
                        && t.RevokedAt == null
                        && t.ExpiresAt > utcRevokedAt)
            .ToListAsync(ct);

        foreach (var token in activeTokens)
        {
            token.RevokedAt = utcRevokedAt;
        }
    }
}