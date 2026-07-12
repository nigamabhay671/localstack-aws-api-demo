using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class AcmController(IAcmService acm, ILogger<AcmController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("certificates")] public async Task<IActionResult> Request([FromBody] RequestAcmCertificateRequest r, CancellationToken ct) { try { return StatusCode(201, await acm.RequestCertificateAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("certificates")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await acm.ListCertificatesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("certificates/{certificateArn}")] public async Task<IActionResult> Describe(string certificateArn, CancellationToken ct) { try { return Ok(await acm.DescribeCertificateAsync(certificateArn, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("certificates/{certificateArn}")] public async Task<IActionResult> Delete(string certificateArn, CancellationToken ct) { try { await acm.DeleteCertificateAsync(certificateArn, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
