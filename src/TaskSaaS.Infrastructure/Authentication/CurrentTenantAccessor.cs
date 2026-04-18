using TaskSaaS.Application.Abstractions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace TaskSaaS.Infrastructure.Authentication;

public sealed class CurrentTenantAccessor(IHttpContextAccessor http) : ICurrentTenant
{
    public Guid? TenantId
    {
        get
        {
            var tenantId = http.HttpContext?.User.FindFirstValue("tenant_id");
            return Guid.TryParse(tenantId, out var id) ? id : null;
            
        }
    }

    public Guid? UserId
    {
        get
        {
            var userId = http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Guid.TryParse(userId, out var id) ? id : null;
        }
    }
}