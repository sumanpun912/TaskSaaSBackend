using TaskSaaS.Domain.Enums;

namespace TaskSaaS.Application.Dtos;

public sealed record TaskDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    TaskWorkStatus Status,
    Guid? AssignedUserId,
    bool IsDeleted,
    DateTimeOffset? DeletedAtUtc,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset UpdatedAtUtc);

public sealed record CreateTaskRequest(Guid ProjectId, string Title, string? Description, TaskWorkStatus Status, Guid? AssignedUserId);

public sealed record UpdateTaskRequest(string Title, string? Description, TaskWorkStatus Status, Guid? AssignedUserId);

public sealed record TaskListQuery(
    int Page = 1,
    int PageSize = 20,
    TaskWorkStatus? Status = null,
    Guid? AssignedUserId = null,
    Guid? ProjectId = null,
    bool IncludeDeleted = false);
