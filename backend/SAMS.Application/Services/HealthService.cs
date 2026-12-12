using SAMS.Application.DTOs;
using SAMS.Application.Exceptions;
using SAMS.Application.Interfaces;
using SAMS.Core.DTOs;
using SAMS.Core.Interfaces;

namespace SAMS.Application.Services;

public sealed class HealthService : IHealthService
{
    private readonly IPrismaApiClient _prismaApiClient;
    private readonly IDateTimeProvider _dateTimeProvider;

    public HealthService(IPrismaApiClient prismaApiClient, IDateTimeProvider dateTimeProvider)
    {
        _prismaApiClient = prismaApiClient;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<HealthStatusDto> CheckHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var prismaHealth = await _prismaApiClient.GetAsync<PrismaHealthDto>("/internal/health", cancellationToken);
            return new HealthStatusDto
            {
                ApiService = "SAMS.API",
                Status = "Healthy",
                PrismaServiceStatus = "Connected",
                DatabaseStatus = prismaHealth.Database,
                CheckedAtUtc = _dateTimeProvider.UtcNow
            };
        }
        catch (PrismaServiceException ex)
        {
            return new HealthStatusDto
            {
                ApiService = "SAMS.API",
                Status = "Degraded",
                PrismaServiceStatus = ex.StatusCode == 401 || ex.StatusCode == 403 ? "Unauthorized" : "Connected",
                DatabaseStatus = ex.StatusCode == 503 ? "Unavailable" : "Error",
                CheckedAtUtc = _dateTimeProvider.UtcNow
            };
        }
        catch (Exception)
        {
            return new HealthStatusDto
            {
                ApiService = "SAMS.API",
                Status = "Degraded",
                PrismaServiceStatus = "Unreachable",
                DatabaseStatus = "Unknown",
                CheckedAtUtc = _dateTimeProvider.UtcNow
            };
        }
    }
}

