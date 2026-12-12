using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAMS.Application.Interfaces;
using SAMS.Core.DTOs;

namespace SAMS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class HealthController : ControllerBase
{
    private readonly IHealthService _healthService;

    public HealthController(IHealthService healthService)
    {
        _healthService = healthService;
    }

    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<HealthStatusDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<HealthStatusDto>>> GetHealth(CancellationToken cancellationToken)
    {
        var status = await _healthService.CheckHealthAsync(cancellationToken);
        return Ok(ApiResponse<HealthStatusDto>.Ok(status, "Health status retrieved successfully."));
    }
}

