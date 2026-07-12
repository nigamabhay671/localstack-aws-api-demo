using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class RedshiftController(IRedshiftService redshift, ILogger<RedshiftController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("clusters")] public async Task<IActionResult> Create([FromBody] CreateRedshiftClusterRequest r, CancellationToken ct) { try { return StatusCode(201, await redshift.CreateClusterAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("clusters")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await redshift.ListClustersAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("clusters/{id}")] public async Task<IActionResult> Describe(string id, CancellationToken ct) { try { return Ok(await redshift.DescribeClusterAsync(id, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("clusters/{id}")] public async Task<IActionResult> Delete(string id, [FromQuery] bool skipSnapshot = true, CancellationToken ct = default) { try { await redshift.DeleteClusterAsync(id, skipSnapshot, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
