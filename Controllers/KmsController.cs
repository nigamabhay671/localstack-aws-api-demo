using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class KmsController(IKmsService kms, ILogger<KmsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("keys")] public async Task<IActionResult> CreateKey([FromBody] CreateKmsKeyRequest r, CancellationToken ct) { try { return StatusCode(201, await kms.CreateKeyAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("keys")] public async Task<IActionResult> ListKeys(CancellationToken ct) { try { return Ok(await kms.ListKeysAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("keys/{keyId}")] public async Task<IActionResult> DescribeKey(string keyId, CancellationToken ct) { try { return Ok(await kms.DescribeKeyAsync(keyId, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("encrypt")] public async Task<IActionResult> Encrypt([FromBody] KmsEncryptRequest r, CancellationToken ct) { try { return Ok(await kms.EncryptAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("decrypt")] public async Task<IActionResult> Decrypt([FromBody] KmsDecryptRequest r, CancellationToken ct) { try { return Ok(await kms.DecryptAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("generate-data-key")] public async Task<IActionResult> GenerateDataKey([FromBody] KmsGenerateDataKeyRequest r, CancellationToken ct) { try { return Ok(await kms.GenerateDataKeyAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("aliases")] public async Task<IActionResult> CreateAlias([FromBody] KmsCreateAliasRequest r, CancellationToken ct) { try { await kms.CreateAliasAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
