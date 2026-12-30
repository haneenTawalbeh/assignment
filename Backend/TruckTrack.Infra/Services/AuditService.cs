
using TruckTrack.Core.DTOs.Audit;
using TruckTrack.Core.DTOs.Common;
using TruckTrack.Core.Entities;
using TruckTrack.Core.Exceptions;
using TruckTrack.Core.Repositories;
using TruckTrack.Core.Services;

namespace TruckTrack.Infra.Services
{
    public class AuditService(IUnitOfWork unitOfWork):IAuditService
    {
        public async Task RecordAsync(int? userId, string action, string entityName, string entityId, string? details = null, CancellationToken ct = default)
        {
            var normalizedAction = NormalizeText(action, nameof(action), 100,true)!;
            var normalizedEntityName = NormalizeText(entityName, nameof(entityName), 100,true)!;
            var normalizedEntityId = NormalizeText(entityId, nameof(entityId), 100,true)!;
            var normalizedDetails = NormalizeText(details, nameof(details), 1000,false);

            var entry = new AuditLog
            {
                UserId = userId,
                Action = normalizedAction,
                EntityName = normalizedEntityName,
                EntityId = normalizedEntityId,
                Details = normalizedDetails,
                Timestamp = DateTime.UtcNow
            };


            await unitOfWork.AuditLogs.AddAsync(entry);
            await unitOfWork.CompleteAsync();


        }

        public async Task<PagedResultDto<AuditLogDto>> GetAuditLogsAsync(
            AuditLogQueryDto query,
            CancellationToken ct = default)
        {
            var fromUtc = query.From.HasValue ? ToUtc(query.From.Value) :(DateTime?)null;
            var toUtc = query.To.HasValue ? ToUtc(query.To.Value) :(DateTime?)null;

            if (fromUtc.HasValue && toUtc.HasValue && fromUtc.Value > toUtc.Value)
                throw new BadRequestException("'From' date cannot be later than 'To' date.");

            var normalizedQuery = query with
            {
                Action = string.IsNullOrWhiteSpace(query.Action) ? null :query.Action.Trim(),
                EntityName = string.IsNullOrWhiteSpace(query.EntityName) ? null : query.EntityName.Trim(),
                From = fromUtc,
                To = toUtc,
                Page = Math.Max(query.Page, 1),
                PageSize = Math.Clamp(query.PageSize, 1, 50)
            };

            return await unitOfWork.AuditLogs.GetPagedAsync(normalizedQuery, ct);


        }




        private static string? NormalizeText(
            string? value,
            string fieldName,
            int maxLength,
            bool required)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                    throw new BadRequestException($"{fieldName} is required.");

                return null;
            }

            var trimmed = value.Trim();
            return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
        }

        private static DateTime ToUtc(DateTime value) => value.Kind switch
        {
            DateTimeKind.Utc => value,
            DateTimeKind.Local => value.ToUniversalTime(),
            _ => DateTime.SpecifyKind(value, DateTimeKind.Utc)
        };


    }
}
