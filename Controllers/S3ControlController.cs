using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/s3control")][Produces("application/json")]
public class S3ControlController(IS3ControlService s3control, ILogger<S3ControlController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("access-points")] public async Task<IActionResult> Create([FromBody] CreateS3AccessPointRequest r, CancellationToken ct) { try { return StatusCode(201, await s3control.CreateAccessPointAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("access-points")] public async Task<IActionResult> List([FromQuery] string accountId, [FromQuery] string? bucket, CancellationToken ct) { try { return Ok(await s3control.ListAccessPointsAsync(accountId, bucket, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("access-points/{name}")] public async Task<IActionResult> Delete([FromQuery] string accountId, string name, CancellationToken ct) { try { await s3control.DeleteAccessPointAsync(accountId, name, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
