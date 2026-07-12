using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/awsconfig")][Produces("application/json")]
public class AwsConfigController(IAwsConfigService config, ILogger<AwsConfigController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("rules")] public async Task<IActionResult> PutRule([FromBody] AwsConfigRuleRequest r, CancellationToken ct) { try { return Ok(await config.PutConfigRuleAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("rules")] public async Task<IActionResult> ListRules(CancellationToken ct) { try { return Ok(await config.ListConfigRulesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("compliance")] public async Task<IActionResult> Compliance(CancellationToken ct) { try { return Ok(await config.GetComplianceSummaryAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("resources/discover")] public async Task<IActionResult> Discover([FromBody] ListDiscoveredResourcesRequest r, CancellationToken ct) { try { return Ok(await config.ListDiscoveredResourcesAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("rules/{name}")] public async Task<IActionResult> Delete(string name, CancellationToken ct) { try { await config.DeleteConfigRuleAsync(name, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
