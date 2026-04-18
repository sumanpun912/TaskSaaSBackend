using TaskSaaS.Application.Common;
using TaskSaaS.Application.Dtos;

namespace TaskSaaS.Application.Services;

public interface IAuditService
{
    Task<PagedResult<AuditLogDto>> ListAsync(AuditListQuery query, CancellationToken ct);
}
