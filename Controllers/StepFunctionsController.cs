using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/stepfunctions")][Produces("application/json")]
public class StepFunctionsController(IStepFunctionsService sfn, ILogger<StepFunctionsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("state-machines")] public async Task<IActionResult> Create([FromBody] CreateStateMachineRequest r, CancellationToken ct) { try { return StatusCode(201, await sfn.CreateStateMachineAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("state-machines")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await sfn.ListStateMachinesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("executions")] public async Task<IActionResult> Start([FromBody] StartExecutionRequest r, CancellationToken ct) { try { return StatusCode(201, await sfn.StartExecutionAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("state-machines/{stateMachineArn}/executions")] public async Task<IActionResult> ListExecutions(string stateMachineArn, CancellationToken ct) { try { return Ok(await sfn.ListExecutionsAsync(stateMachineArn, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("executions/{executionArn}")] public async Task<IActionResult> Describe(string executionArn, CancellationToken ct) { try { return Ok(await sfn.DescribeExecutionAsync(executionArn, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("state-machines/{stateMachineArn}")] public async Task<IActionResult> Delete(string stateMachineArn, CancellationToken ct) { try { await sfn.DeleteStateMachineAsync(stateMachineArn, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
