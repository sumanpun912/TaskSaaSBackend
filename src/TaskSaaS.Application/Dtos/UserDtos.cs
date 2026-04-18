using TaskSaaS.Domain.Enums;

namespace TaskSaaS.Application.Dtos;

public sealed record UserDto(Guid Id, string Email, UserRole Role, bool IsActive, DateTimeOffset CreatedAtUtc);

public sealed record CreateUserRequest(string Email, string Password, UserRole Role);

public sealed record UpdateUserRoleRequest(UserRole Role);
