using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/cloudformation")][Produces("application/json")]
public class CloudFormationController(ICloudFormationService cfn, ILogger<CloudFormationController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("stacks")] public async Task<IActionResult> Create([FromBody] CreateCfStackRequest r, CancellationToken ct) { try { return StatusCode(201, await cfn.CreateStackAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("stacks")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await cfn.ListStacksAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("stacks/{stackName}")] public async Task<IActionResult> Describe(string stackName, CancellationToken ct) { try { return Ok(await cfn.DescribeStackAsync(stackName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("stacks/{stackName}/resources")] public async Task<IActionResult> ListResources(string stackName, CancellationToken ct) { try { return Ok(await cfn.ListStackResourcesAsync(stackName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("stacks/{stackName}/outputs")] public async Task<IActionResult> Outputs(string stackName, CancellationToken ct) { try { return Ok(await cfn.GetStackOutputsAsync(stackName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("stacks/{stackName}")] public async Task<IActionResult> Delete(string stackName, CancellationToken ct) { try { await cfn.DeleteStackAsync(stackName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
