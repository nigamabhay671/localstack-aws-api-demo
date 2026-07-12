using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class EventBridgeController(
    IEventBridgeService eventBridgeService,
    ILogger<EventBridgeController> logger) : ControllerBase
{
    /// <summary>Create a new EventBridge custom event bus</summary>
    [HttpPost("buses")]
    [ProducesResponseType<CreateEventBusResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateEventBus(
        [FromBody] CreateEventBusRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.EventBusName))
            return BadRequest(new ProblemDetails { Title = "EventBusName is required." });

        try
        {
            var result = await eventBridgeService.CreateEventBusAsync(request, cancellationToken);
            return StatusCode(201, result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create event bus: {EventBusName}", request.EventBusName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to create event bus.", Detail = ex.Message });
        }
    }

    /// <summary>List all EventBridge event buses</summary>
    [HttpGet("buses")]
    [ProducesResponseType<ListEventBusesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListEventBuses(CancellationToken cancellationToken)
    {
        try
        {
            var result = await eventBridgeService.ListEventBusesAsync(cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to list event buses");
            return StatusCode(500, new ProblemDetails { Title = "Failed to list event buses.", Detail = ex.Message });
        }
    }

    /// <summary>
    /// Publish an event to an EventBridge bus.
    /// Detail must be a valid JSON string, e.g. {"orderId":"123"}.
    /// </summary>
    [HttpPost("events")]
    [ProducesResponseType<PutEventResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutEvent(
        [FromBody] PutEventRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.EventBusName))
            return BadRequest(new ProblemDetails { Title = "EventBusName is required." });

        if (string.IsNullOrWhiteSpace(request.Source))
            return BadRequest(new ProblemDetails { Title = "Source is required." });

        if (string.IsNullOrWhiteSpace(request.DetailType))
            return BadRequest(new ProblemDetails { Title = "DetailType is required." });

        if (string.IsNullOrWhiteSpace(request.Detail))
            return BadRequest(new ProblemDetails { Title = "Detail is required (must be a JSON string)." });

        try
        {
            var result = await eventBridgeService.PutEventAsync(request, cancellationToken);

            if (!result.Success)
                return StatusCode(500, new ProblemDetails { Title = "Event publishing failed.", Detail = result.ErrorMessage });

            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to put event to bus: {EventBusName}", request.EventBusName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to put event.", Detail = ex.Message });
        }
    }

    /// <summary>
    /// Create or update an EventBridge rule with an event pattern.
    /// EventPattern example: {"source":["my.app"],"detail-type":["OrderPlaced"]}
    /// </summary>
    [HttpPut("rules")]
    [ProducesResponseType<PutRuleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> PutRule(
        [FromBody] PutRuleRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RuleName))
            return BadRequest(new ProblemDetails { Title = "RuleName is required." });

        if (string.IsNullOrWhiteSpace(request.EventBusName))
            return BadRequest(new ProblemDetails { Title = "EventBusName is required." });

        if (string.IsNullOrWhiteSpace(request.EventPattern))
            return BadRequest(new ProblemDetails { Title = "EventPattern is required (must be a JSON string)." });

        try
        {
            var result = await eventBridgeService.PutRuleAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create rule: {RuleName}", request.RuleName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to create rule.", Detail = ex.Message });
        }
    }

    /// <summary>List all rules for a specific event bus</summary>
    [HttpGet("buses/{eventBusName}/rules")]
    [ProducesResponseType<List<EventRuleInfo>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListRules(string eventBusName, CancellationToken cancellationToken)
    {
        try
        {
            var rules = await eventBridgeService.ListRulesAsync(eventBusName, cancellationToken);
            return Ok(rules);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to list rules for bus: {EventBusName}", eventBusName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to list rules.", Detail = ex.Message });
        }
    }

    /// <summary>Delete a specific rule from an event bus</summary>
    [HttpDelete("buses/{eventBusName}/rules/{ruleName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteRule(
        string eventBusName,
        string ruleName,
        CancellationToken cancellationToken)
    {
        try
        {
            await eventBridgeService.DeleteRuleAsync(ruleName, eventBusName, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete rule: {RuleName}", ruleName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to delete rule.", Detail = ex.Message });
        }
    }

    /// <summary>Delete an entire event bus</summary>
    [HttpDelete("buses/{eventBusName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteEventBus(string eventBusName, CancellationToken cancellationToken)
    {
        try
        {
            await eventBridgeService.DeleteEventBusAsync(eventBusName, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete event bus: {EventBusName}", eventBusName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to delete event bus.", Detail = ex.Message });
        }
    }
}
