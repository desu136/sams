using SAMS.Application.DTOs;
using SAMS.Application.Interfaces;

namespace SAMS.Application.Services;

public sealed class RoleService : IRoleService
{
    private readonly IPrismaApiClient _prismaApiClient;

    public RoleService(IPrismaApiClient prismaApiClient)
    {
        _prismaApiClient = prismaApiClient;
    }

    public async Task<IReadOnlyCollection<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        return await _prismaApiClient.GetAsync<IReadOnlyCollection<RoleDto>>("/internal/roles", cancellationToken);
    }
}

