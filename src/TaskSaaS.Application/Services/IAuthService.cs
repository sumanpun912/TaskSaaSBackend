using TaskSaaS.Application.Dtos;

namespace TaskSaaS.Application.Services;

public interface IAuthService
{
    Task<TokenResponse> RegisterAsync(RegisterRequest request, string? ipAddress, CancellationToken ct);
    Task<TokenResponse> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken ct);
    Task<TokenResponse> RefreshAsync(RefreshRequest request, string? ipAddress, CancellationToken ct);
    Task RevokeRefreshAsync(string refreshToken, CancellationToken ct);
}
