using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SwfController(ISwfService swf, ILogger<SwfController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("domains")] public async Task<IActionResult> Register([FromBody] RegisterSwfDomainRequest r, CancellationToken ct) { try { return StatusCode(201, await swf.RegisterDomainAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await swf.ListDomainsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("activity-types")] public async Task<IActionResult> RegisterActivity([FromBody] RegisterSwfActivityRequest r, CancellationToken ct) { try { return StatusCode(201, await swf.RegisterActivityTypeAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains/{domain}/activity-types")] public async Task<IActionResult> ListActivities(string domain, CancellationToken ct) { try { return Ok(await swf.ListActivityTypesAsync(domain, ct)); } catch (Exception ex) { return Err(ex); } }
}
