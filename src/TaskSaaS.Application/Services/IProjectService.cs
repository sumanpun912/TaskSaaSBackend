using TaskSaaS.Application.Common;
using TaskSaaS.Application.Dtos;

namespace TaskSaaS.Application.Services;

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> ListAsync(int page, int pageSize, CancellationToken ct);
    Task<ProjectDto> GetByIdAsync(Guid id, CancellationToken ct);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct);
    Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken ct);
    Task DeleteAsync(Guid id, CancellationToken ct);
}
