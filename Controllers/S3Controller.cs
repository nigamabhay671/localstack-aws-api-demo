using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class S3Controller(IS3Service s3, ILogger<S3Controller> logger) : ControllerBase
{
    [HttpPost("buckets")] public async Task<IActionResult> CreateBucket([FromBody] CreateBucketRequest r, CancellationToken ct) { try { return StatusCode(201, await s3.CreateBucketAsync(r, ct)); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpGet("buckets")] public async Task<IActionResult> ListBuckets(CancellationToken ct) { try { return Ok(await s3.ListBucketsAsync(ct)); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpPost("buckets/{bucketName}/objects")] public async Task<IActionResult> PutObject(string bucketName, [FromBody] PutS3ObjectRequest r, CancellationToken ct) { try { return Ok(await s3.PutObjectAsync(r with { BucketName = bucketName }, ct)); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpGet("buckets/{bucketName}/objects/{**key}")] public async Task<IActionResult> GetObject(string bucketName, string key, CancellationToken ct) { try { return Ok(await s3.GetObjectAsync(bucketName, key, ct)); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpGet("buckets/{bucketName}/objects")] public async Task<IActionResult> ListObjects(string bucketName, [FromQuery] string? prefix, [FromQuery] int maxKeys = 100, CancellationToken ct = default) { try { return Ok(await s3.ListObjectsAsync(new ListS3ObjectsRequest(bucketName, prefix, maxKeys), ct)); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpDelete("buckets/{bucketName}/objects/{**key}")] public async Task<IActionResult> DeleteObject(string bucketName, string key, CancellationToken ct) { try { await s3.DeleteObjectAsync(bucketName, key, ct); return NoContent(); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
    [HttpDelete("buckets/{bucketName}")] public async Task<IActionResult> DeleteBucket(string bucketName, CancellationToken ct) { try { await s3.DeleteBucketAsync(bucketName, ct); return NoContent(); } catch (Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); } }
}
