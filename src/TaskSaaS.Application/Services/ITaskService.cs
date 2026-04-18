using TaskSaaS.Application.Common;
using TaskSaaS.Application.Dtos;

namespace TaskSaaS.Application.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> ListAsync(TaskListQuery query, CancellationToken ct);
    Task<TaskDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken ct);
    Task<TaskDto> UpdateAsync(Guid id, UpdateTaskRequest request, CancellationToken ct);
    Task SoftDeleteAsync(Guid id, CancellationToken ct);
}
