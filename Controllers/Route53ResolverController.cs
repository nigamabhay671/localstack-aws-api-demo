using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/route53resolver")][Produces("application/json")]
public class Route53ResolverController(IRoute53ResolverService resolver, ILogger<Route53ResolverController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("endpoints")] public async Task<IActionResult> Create([FromBody] CreateResolverEndpointRequest r, CancellationToken ct) { try { return StatusCode(201, await resolver.CreateResolverEndpointAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("endpoints")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await resolver.ListResolverEndpointsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("rules")] public async Task<IActionResult> CreateRule([FromBody] CreateResolverRuleRequest r, CancellationToken ct) { try { return StatusCode(201, await resolver.CreateResolverRuleAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("rules")] public async Task<IActionResult> ListRules(CancellationToken ct) { try { return Ok(await resolver.ListResolverRulesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("endpoints/{id}")] public async Task<IActionResult> Delete(string id, CancellationToken ct) { try { await resolver.DeleteResolverEndpointAsync(id, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
