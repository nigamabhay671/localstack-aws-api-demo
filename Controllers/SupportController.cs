using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SupportController(ISupportService support, ILogger<SupportController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpGet("services")] public async Task<IActionResult> ListServices([FromQuery] string? language, CancellationToken ct) { try { return Ok(await support.ListServicesAsync(language, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("cases")] public async Task<IActionResult> ListCases(CancellationToken ct) { try { return Ok(await support.ListCasesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("cases")] public async Task<IActionResult> CreateCase([FromBody] CreateSupportCaseRequest r, CancellationToken ct) { try { return StatusCode(201, await support.CreateCaseAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
}
