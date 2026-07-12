using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class StsController(IStsService sts, ILogger<StsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpGet("caller-identity")] public async Task<IActionResult> GetCallerIdentity(CancellationToken ct) { try { return Ok(await sts.GetCallerIdentityAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("assume-role")] public async Task<IActionResult> AssumeRole([FromBody] AssumeRoleRequest r, CancellationToken ct) { try { return Ok(await sts.AssumeRoleAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
}
