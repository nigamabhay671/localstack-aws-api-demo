using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SqsController(
    ISqsService sqsService,
    ILogger<SqsController> logger) : ControllerBase
{
    /// <summary>Create a new SQS queue</summary>
    [HttpPost("queues")]
    [ProducesResponseType<CreateQueueResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateQueue(
        [FromBody] CreateQueueRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.QueueName))
            return BadRequest(new ProblemDetails { Title = "QueueName is required." });

        try
        {
            var result = await sqsService.CreateQueueAsync(request, cancellationToken);
            return StatusCode(201, result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create queue: {QueueName}", request.QueueName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to create queue.", Detail = ex.Message });
        }
    }

    /// <summary>List all SQS queues with their approximate message counts</summary>
    [HttpGet("queues")]
    [ProducesResponseType<List<QueueInfo>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListQueues(CancellationToken cancellationToken)
    {
        try
        {
            var queues = await sqsService.ListQueuesAsync(cancellationToken);
            return Ok(queues);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to list queues");
            return StatusCode(500, new ProblemDetails { Title = "Failed to list queues.", Detail = ex.Message });
        }
    }

    /// <summary>Get detailed attributes for a specific queue</summary>
    [HttpGet("queues/info")]
    [ProducesResponseType<QueueInfo>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetQueueInfo(
        [FromQuery] string queueUrl,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(queueUrl))
            return BadRequest(new ProblemDetails { Title = "queueUrl query parameter is required." });

        try
        {
            var info = await sqsService.GetQueueInfoAsync(queueUrl, cancellationToken);
            return Ok(info);
        }
        catch (Amazon.SQS.Model.QueueDoesNotExistException)
        {
            return NotFound(new ProblemDetails { Title = $"Queue not found: {queueUrl}" });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get queue info: {QueueUrl}", queueUrl);
            return StatusCode(500, new ProblemDetails { Title = "Failed to get queue info.", Detail = ex.Message });
        }
    }

    /// <summary>Send a message to an SQS queue</summary>
    [HttpPost("messages")]
    [ProducesResponseType<SendMessageResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SendMessage(
        [FromBody] SendMessageRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.QueueUrl))
            return BadRequest(new ProblemDetails { Title = "QueueUrl is required." });

        if (string.IsNullOrWhiteSpace(request.MessageBody))
            return BadRequest(new ProblemDetails { Title = "MessageBody is required." });

        try
        {
            var result = await sqsService.SendMessageAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send message to: {QueueUrl}", request.QueueUrl);
            return StatusCode(500, new ProblemDetails { Title = "Failed to send message.", Detail = ex.Message });
        }
    }

    /// <summary>Receive messages from an SQS queue (up to 10 at a time)</summary>
    [HttpPost("messages/receive")]
    [ProducesResponseType<ReceiveMessagesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ReceiveMessages(
        [FromBody] ReceiveMessagesRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.QueueUrl))
            return BadRequest(new ProblemDetails { Title = "QueueUrl is required." });

        try
        {
            var result = await sqsService.ReceiveMessagesAsync(request, cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to receive messages from: {QueueUrl}", request.QueueUrl);
            return StatusCode(500, new ProblemDetails { Title = "Failed to receive messages.", Detail = ex.Message });
        }
    }

    /// <summary>Delete a processed message from an SQS queue using its receipt handle</summary>
    [HttpDelete("messages")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteMessage(
        [FromBody] DeleteMessageRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.QueueUrl) || string.IsNullOrWhiteSpace(request.ReceiptHandle))
            return BadRequest(new ProblemDetails { Title = "QueueUrl and ReceiptHandle are required." });

        try
        {
            await sqsService.DeleteMessageAsync(request, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete message from: {QueueUrl}", request.QueueUrl);
            return StatusCode(500, new ProblemDetails { Title = "Failed to delete message.", Detail = ex.Message });
        }
    }

    /// <summary>Delete an SQS queue entirely</summary>
    [HttpDelete("queues")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteQueue(
        [FromQuery] string queueUrl,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(queueUrl))
            return BadRequest(new ProblemDetails { Title = "queueUrl query parameter is required." });

        try
        {
            await sqsService.DeleteQueueAsync(queueUrl, cancellationToken);
            return NoContent();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete queue: {QueueUrl}", queueUrl);
            return StatusCode(500, new ProblemDetails { Title = "Failed to delete queue.", Detail = ex.Message });
        }
    }
}
