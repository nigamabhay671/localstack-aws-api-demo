using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class KinesisController(IKinesisService kinesis, ILogger<KinesisController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("streams")] public async Task<IActionResult> CreateStream([FromBody] CreateKinesisStreamRequest r, CancellationToken ct) { try { return StatusCode(201, await kinesis.CreateStreamAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("streams")] public async Task<IActionResult> ListStreams(CancellationToken ct) { try { return Ok(await kinesis.ListStreamsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("streams/{streamName}/records")] public async Task<IActionResult> PutRecord(string streamName, [FromBody] PutKinesisRecordRequest r, CancellationToken ct) { try { return Ok(await kinesis.PutRecordAsync(r with { StreamName = streamName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("streams/{streamName}/records/get")] public async Task<IActionResult> GetRecords(string streamName, [FromBody] GetKinesisRecordsRequest r, CancellationToken ct) { try { return Ok(await kinesis.GetRecordsAsync(r with { StreamName = streamName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("streams/{streamName}")] public async Task<IActionResult> DeleteStream(string streamName, CancellationToken ct) { try { await kinesis.DeleteStreamAsync(streamName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}

[ApiController][Route("api/firehose")][Produces("application/json")]
public class FirehoseController(IFirehoseService firehose, ILogger<FirehoseController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("streams")] public async Task<IActionResult> CreateDeliveryStream([FromBody] CreateFirehoseStreamRequest r, CancellationToken ct) { try { return StatusCode(201, await firehose.CreateDeliveryStreamAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("streams")] public async Task<IActionResult> ListDeliveryStreams(CancellationToken ct) { try { return Ok(await firehose.ListDeliveryStreamsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("streams/{streamName}/records")] public async Task<IActionResult> PutRecord(string streamName, [FromBody] PutFirehoseRecordRequest r, CancellationToken ct) { try { return Ok(await firehose.PutRecordAsync(r with { DeliveryStreamName = streamName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("streams/{streamName}")] public async Task<IActionResult> DeleteDeliveryStream(string streamName, CancellationToken ct) { try { await firehose.DeleteDeliveryStreamAsync(streamName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
