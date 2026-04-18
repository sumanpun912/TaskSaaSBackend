using TaskSaaS.Domain.Enums;

namespace TaskSaaS.Domain.Entities;

public sealed class TaskItem
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public Tenant Tenant { get; set; } = null!;

    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;

    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TaskWorkStatus Status { get; set; }
    public Guid? AssignedUserId { get; set; }
    public User? AssignedUser { get; set; }

    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset UpdatedAtUtc { get; set; }
}