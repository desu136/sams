namespace SAMS.Core.DTOs;

public sealed class HealthStatusDto
{
    public string ApiService { get; init; } = "SAMS.API";
    public string Status { get; init; } = "Healthy";
    public string PrismaServiceStatus { get; init; } = "Unknown";
    public string DatabaseStatus { get; init; } = "Unknown";
    public DateTime CheckedAtUtc { get; init; } = DateTime.UtcNow;
}

