using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class Ec2Controller(IEc2Service ec2, ILogger<Ec2Controller> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpGet("instances")] public async Task<IActionResult> Instances(CancellationToken ct) { try { return Ok(await ec2.DescribeInstancesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("key-pairs")] public async Task<IActionResult> ListKeyPairs(CancellationToken ct) { try { return Ok(await ec2.ListKeyPairsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("key-pairs")] public async Task<IActionResult> CreateKeyPair([FromBody] CreateKeyPairRequest r, CancellationToken ct) { try { return StatusCode(201, await ec2.CreateKeyPairAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("vpcs")] public async Task<IActionResult> ListVpcs(CancellationToken ct) { try { return Ok(await ec2.ListVpcsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("security-groups")] public async Task<IActionResult> ListSgs([FromQuery] string? vpcId, CancellationToken ct) { try { return Ok(await ec2.ListSecurityGroupsAsync(vpcId, ct)); } catch (Exception ex) { return Err(ex); } }
}
