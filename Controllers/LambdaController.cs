using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class LambdaController(ILambdaService lambda, ILogger<LambdaController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("functions")] public async Task<IActionResult> CreateFunction([FromBody] CreateLambdaFunctionRequest r, CancellationToken ct) { try { return StatusCode(201, await lambda.CreateFunctionAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("functions")] public async Task<IActionResult> ListFunctions(CancellationToken ct) { try { return Ok(await lambda.ListFunctionsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("functions/{functionName}")] public async Task<IActionResult> GetFunction(string functionName, CancellationToken ct) { try { return Ok(await lambda.GetFunctionAsync(functionName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("functions/{functionName}/invoke")] public async Task<IActionResult> Invoke(string functionName, [FromBody] InvokeLambdaRequest r, CancellationToken ct) { try { return Ok(await lambda.InvokeAsync(r with { FunctionName = functionName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPut("functions/{functionName}/environment")] public async Task<IActionResult> UpdateEnvironment(string functionName, [FromBody] UpdateLambdaEnvRequest r, CancellationToken ct) { try { await lambda.UpdateEnvironmentAsync(r with { FunctionName = functionName }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("functions/{functionName}")] public async Task<IActionResult> DeleteFunction(string functionName, CancellationToken ct) { try { await lambda.DeleteFunctionAsync(functionName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
