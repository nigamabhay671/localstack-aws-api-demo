using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/apigateway")][Produces("application/json")]
public class ApiGatewayController(IApiGatewayService apigw, ILogger<ApiGatewayController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("rest-apis")] public async Task<IActionResult> Create([FromBody] CreateRestApiRequest r, CancellationToken ct) { try { return StatusCode(201, await apigw.CreateRestApiAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("rest-apis")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await apigw.ListRestApisAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("rest-apis/{restApiId}/resources")] public async Task<IActionResult> ListResources(string restApiId, CancellationToken ct) { try { return Ok(await apigw.ListResourcesAsync(restApiId, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("rest-apis/{restApiId}/resources")] public async Task<IActionResult> CreateResource(string restApiId, [FromBody] CreateApiResourceRequest r, CancellationToken ct) { try { return StatusCode(201, await apigw.CreateResourceAsync(r with { RestApiId = restApiId }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("rest-apis/{restApiId}/deployments")] public async Task<IActionResult> Deploy(string restApiId, [FromBody] CreateDeploymentRequest r, CancellationToken ct) { try { return StatusCode(201, await apigw.CreateDeploymentAsync(r with { RestApiId = restApiId }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("rest-apis/{restApiId}")] public async Task<IActionResult> Delete(string restApiId, CancellationToken ct) { try { await apigw.DeleteRestApiAsync(restApiId, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
