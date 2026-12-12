namespace SAMS.Application.DTOs;

public sealed class RoleDto
{
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
}

public sealed class PrismaHealthDto
{
    public string Service { get; init; } = string.Empty;
    public string Database { get; init; } = string.Empty;
    public string Timestamp { get; init; } = string.Empty;
}

