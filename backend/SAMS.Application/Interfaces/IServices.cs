using SAMS.Application.DTOs;
using SAMS.Core.DTOs;

namespace SAMS.Application.Interfaces;

public interface IHealthService
{
    Task<HealthStatusDto> CheckHealthAsync(CancellationToken cancellationToken = default);
}

public interface IRoleService
{
    Task<IReadOnlyCollection<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);
}

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
}

public interface IJwtTokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateToken(UserSummaryDto user);
}

public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string storedHash);
}

