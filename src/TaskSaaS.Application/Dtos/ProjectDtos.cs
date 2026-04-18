namespace TaskSaaS.Application.Dtos;

public sealed record ProjectDto(Guid Id, string Name, string? Description, DateTimeOffset CreatedAtUtc, DateTimeOffset UpdatedAtUtc);

public sealed record CreateProjectRequest(string Name, string? Description);

public sealed record UpdateProjectRequest(string Name, string? Description);
