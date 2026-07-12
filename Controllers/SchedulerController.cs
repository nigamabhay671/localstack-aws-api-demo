using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SchedulerController(ISchedulerService scheduler, ILogger<SchedulerController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("groups")] public async Task<IActionResult> CreateGroup([FromBody] CreateScheduleGroupRequest r, CancellationToken ct) { try { return StatusCode(201, await scheduler.CreateScheduleGroupAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("groups")] public async Task<IActionResult> ListGroups(CancellationToken ct) { try { return Ok(await scheduler.ListScheduleGroupsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("schedules")] public async Task<IActionResult> CreateSchedule([FromBody] CreateScheduleRequest r, CancellationToken ct) { try { return StatusCode(201, await scheduler.CreateScheduleAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("schedules")] public async Task<IActionResult> ListSchedules([FromQuery] string? group, CancellationToken ct) { try { return Ok(await scheduler.ListSchedulesAsync(group, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("groups/{group}/schedules/{name}")] public async Task<IActionResult> GetSchedule(string group, string name, CancellationToken ct) { try { return Ok(await scheduler.GetScheduleAsync(name, group, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("groups/{group}/schedules/{name}")] public async Task<IActionResult> DeleteSchedule(string group, string name, CancellationToken ct) { try { await scheduler.DeleteScheduleAsync(name, group, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("groups/{group}")] public async Task<IActionResult> DeleteGroup(string group, CancellationToken ct) { try { await scheduler.DeleteScheduleGroupAsync(group, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
