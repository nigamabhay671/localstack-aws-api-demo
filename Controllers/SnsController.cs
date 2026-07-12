using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class SnsController(ISnsService sns, ILogger<SnsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("topics")] public async Task<IActionResult> CreateTopic([FromBody] CreateSnsTopicRequest r, CancellationToken ct) { try { return StatusCode(201, await sns.CreateTopicAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("topics")] public async Task<IActionResult> ListTopics(CancellationToken ct) { try { return Ok(await sns.ListTopicsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("publish")] public async Task<IActionResult> Publish([FromBody] SnsPublishRequest r, CancellationToken ct) { try { return Ok(await sns.PublishAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("subscriptions")] public async Task<IActionResult> Subscribe([FromBody] SnsSubscribeRequest r, CancellationToken ct) { try { return Ok(await sns.SubscribeAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("subscriptions")] public async Task<IActionResult> ListSubscriptions(CancellationToken ct) { try { return Ok(await sns.ListSubscriptionsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("subscriptions/{subscriptionArn}")] public async Task<IActionResult> Unsubscribe(string subscriptionArn, CancellationToken ct) { try { await sns.UnsubscribeAsync(subscriptionArn, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("topics/{topicArn}")] public async Task<IActionResult> DeleteTopic(string topicArn, CancellationToken ct) { try { await sns.DeleteTopicAsync(topicArn, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
