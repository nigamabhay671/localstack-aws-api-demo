using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/cloudwatch")][Produces("application/json")]
public class CloudWatchController(ICloudWatchService cw, ILogger<CloudWatchController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("metrics")] public async Task<IActionResult> PutMetric([FromBody] PutMetricRequest r, CancellationToken ct) { try { await cw.PutMetricAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("metrics/statistics")] public async Task<IActionResult> GetStats([FromBody] GetMetricStatsRequest r, CancellationToken ct) { try { return Ok(await cw.GetMetricStatisticsAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("alarms")] public async Task<IActionResult> CreateAlarm([FromBody] CreateAlarmRequest r, CancellationToken ct) { try { return StatusCode(201, await cw.CreateAlarmAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("alarms")] public async Task<IActionResult> ListAlarms([FromQuery] string? prefix, CancellationToken ct) { try { return Ok(await cw.ListAlarmsAsync(prefix, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("alarms/{alarmName}")] public async Task<IActionResult> DeleteAlarm(string alarmName, CancellationToken ct) { try { await cw.DeleteAlarmAsync(alarmName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}

[ApiController][Route("api/cloudwatch/logs")][Produces("application/json")]
public class CloudWatchLogsController(ICloudWatchLogsService cwl, ILogger<CloudWatchLogsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("groups")] public async Task<IActionResult> CreateLogGroup([FromBody] CreateLogGroupRequest r, CancellationToken ct) { try { await cwl.CreateLogGroupAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("groups")] public async Task<IActionResult> ListLogGroups([FromQuery] string? prefix, CancellationToken ct) { try { return Ok(await cwl.ListLogGroupsAsync(prefix, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("groups/{logGroupName}/streams")] public async Task<IActionResult> CreateLogStream(string logGroupName, [FromBody] CreateLogStreamRequest r, CancellationToken ct) { try { await cwl.CreateLogStreamAsync(r with { LogGroupName = logGroupName }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("groups/{logGroupName}/streams/{logStreamName}/events")] public async Task<IActionResult> PutLogEvents(string logGroupName, string logStreamName, [FromBody] PutLogEventsRequest r, CancellationToken ct) { try { await cwl.PutLogEventsAsync(r with { LogGroupName = logGroupName, LogStreamName = logStreamName }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("groups/{logGroupName}/streams/{logStreamName}/events/query")] public async Task<IActionResult> GetLogEvents(string logGroupName, string logStreamName, [FromBody] GetLogEventsRequest r, CancellationToken ct) { try { return Ok(await cwl.GetLogEventsAsync(r with { LogGroupName = logGroupName, LogStreamName = logStreamName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("groups/{logGroupName}")] public async Task<IActionResult> DeleteLogGroup(string logGroupName, CancellationToken ct) { try { await cwl.DeleteLogGroupAsync(logGroupName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
