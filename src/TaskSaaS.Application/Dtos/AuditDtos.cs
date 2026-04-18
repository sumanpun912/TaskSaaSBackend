namespace TaskSaaS.Application.Dtos;

public sealed record AuditLogDto(
    Guid Id,
    string EntityType,
    Guid EntityId,
    string Action,
    string? OldValuesJson,
    string? NewValuesJson,
    Guid UserId,
    DateTimeOffset CreatedAtUtc);

public sealed record AuditListQuery(int Page = 1, int PageSize = 50);
