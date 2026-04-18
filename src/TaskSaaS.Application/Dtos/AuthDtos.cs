namespace TaskSaaS.Application.Dtos;

public sealed record RegisterRequest(string TenantName, string Email, string Password);

public sealed record LoginRequest(string TenantSlug, string Email, string Password);

public sealed record TokenResponse(string AccessToken, string RefreshToken, DateTimeOffset AccessTokenExpiresAtUtc);

public sealed record RefreshRequest(string RefreshToken);
