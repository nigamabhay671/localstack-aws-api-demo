using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class HealthController(ILocalStackHealthService healthService) : ControllerBase
{
    /// <summary>Get full LocalStack health status including all services</summary>
    [HttpGet("localstack")]
    [ProducesResponseType<LocalStackHealthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<LocalStackHealthResponse>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetLocalStackHealth(CancellationToken cancellationToken)
    {
        var health = await healthService.GetHealthAsync(cancellationToken);

        return health.IsHealthy
            ? Ok(health)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, health);
    }

    /// <summary>Check if a specific LocalStack service is running (e.g. secretsmanager, sqs, events)</summary>
    [HttpGet("localstack/service/{serviceName}")]
    [ProducesResponseType<ServiceHealthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ServiceHealthResponse>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetServiceHealth(string serviceName, CancellationToken cancellationToken)
    {
        var isHealthy = await healthService.IsServiceHealthyAsync(serviceName, cancellationToken);
        var result    = new ServiceHealthResponse(serviceName, isHealthy, DateTime.UtcNow);

        return isHealthy
            ? Ok(result)
            : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
    }
}
