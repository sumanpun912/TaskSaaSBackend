using TaskSaaS.Application.Common;
using TaskSaaS.Application.Dtos;

namespace TaskSaaS.Application.Services;

public interface IUserAdminService
{
    Task<PagedResult<UserDto>> ListAsync(int page, int pageSize, CancellationToken ct);
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct);
    Task<UserDto> UpdateRoleAsync(Guid userId, UpdateUserRoleRequest request, CancellationToken ct);
}
