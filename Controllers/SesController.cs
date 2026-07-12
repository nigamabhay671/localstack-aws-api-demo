using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SesController(ISesService ses, ILogger<SesController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("identities/verify")] public async Task<IActionResult> VerifyEmail([FromBody] SesVerifyEmailRequest r, CancellationToken ct) { try { await ses.VerifyEmailIdentityAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("identities")] public async Task<IActionResult> ListIdentities(CancellationToken ct) { try { return Ok(await ses.ListIdentitiesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("emails/send")] public async Task<IActionResult> SendEmail([FromBody] SesSendEmailRequest r, CancellationToken ct) { try { return Ok(await ses.SendEmailAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("quota")] public async Task<IActionResult> GetQuota(CancellationToken ct) { try { return Ok(await ses.GetSendQuotaAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("identities/{identity}")] public async Task<IActionResult> DeleteIdentity(string identity, CancellationToken ct) { try { await ses.DeleteIdentityAsync(identity, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
