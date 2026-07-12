using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class TranscribeController(ITranscribeService transcribe, ILogger<TranscribeController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("jobs")] public async Task<IActionResult> Start([FromBody] StartTranscriptionRequest r, CancellationToken ct) { try { return StatusCode(201, await transcribe.StartTranscriptionJobAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("jobs")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await transcribe.ListTranscriptionJobsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("jobs/{jobName}")] public async Task<IActionResult> Get(string jobName, CancellationToken ct) { try { return Ok(await transcribe.GetTranscriptionJobAsync(jobName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("jobs/{jobName}")] public async Task<IActionResult> Delete(string jobName, CancellationToken ct) { try { await transcribe.DeleteTranscriptionJobAsync(jobName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
