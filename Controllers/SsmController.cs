using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SsmController(ISsmService ssm, ILogger<SsmController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("parameters")] public async Task<IActionResult> PutParameter([FromBody] PutSsmParameterRequest r, CancellationToken ct) { try { await ssm.PutParameterAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("parameters/{name}")] public async Task<IActionResult> GetParameter(string name, [FromQuery] bool decrypt = true, CancellationToken ct = default) { try { return Ok(await ssm.GetParameterAsync(name, decrypt, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("parameters/by-path")] public async Task<IActionResult> GetByPath([FromBody] GetSsmParametersByPathRequest r, CancellationToken ct) { try { return Ok(await ssm.GetParametersByPathAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("parameters")] public async Task<IActionResult> ListParameters(CancellationToken ct) { try { return Ok(await ssm.ListParametersAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("parameters/{name}")] public async Task<IActionResult> DeleteParameter(string name, CancellationToken ct) { try { await ssm.DeleteParameterAsync(name, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
