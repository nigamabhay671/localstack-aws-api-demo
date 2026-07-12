using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/route53")][Produces("application/json")]
public class Route53Controller(IRoute53Service r53, ILogger<Route53Controller> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("zones")] public async Task<IActionResult> CreateZone([FromBody] CreateHostedZoneRequest r, CancellationToken ct) { try { return StatusCode(201, await r53.CreateHostedZoneAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("zones")] public async Task<IActionResult> ListZones(CancellationToken ct) { try { return Ok(await r53.ListHostedZonesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("zones/{hostedZoneId}/records")] public async Task<IActionResult> ListRecords(string hostedZoneId, CancellationToken ct) { try { return Ok(await r53.ListRecordsAsync(hostedZoneId, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("zones/{hostedZoneId}/records")] public async Task<IActionResult> UpsertRecord(string hostedZoneId, [FromBody] UpsertDnsRecordRequest r, CancellationToken ct) { try { await r53.UpsertRecordAsync(r with { HostedZoneId = hostedZoneId }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("zones/{hostedZoneId}")] public async Task<IActionResult> DeleteZone(string hostedZoneId, CancellationToken ct) { try { await r53.DeleteHostedZoneAsync(hostedZoneId, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
