using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class SecretsController(
    ISecretsManagerService secretsService,
    ILogger<SecretsController> logger) : ControllerBase
{
    /// <summary>Create a new secret in Secrets Manager (LocalStack)</summary>
    [HttpPost]
    [ProducesResponseType<CreateSecretResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateSecret(
        [FromBody] CreateSecretRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SecretName))
            return BadRequest(new ProblemDetails { Title = "SecretName is required." });

        if (string.IsNullOrWhiteSpace(request.SecretValue))
            return BadRequest(new ProblemDetails { Title = "SecretValue is required." });

        try
        {
            var result = await secretsService.CreateSecretAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetSecret), new { secretName = result.SecretName }, result);
        }
        catch (Amazon.SecretsManager.Model.ResourceExistsException)
        {
            return Conflict(new ProblemDetails { Title = $"Secret '{request.SecretName}' already exists." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to create secret: {SecretName}", request.SecretName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to create secret.", Detail = ex.Message });
        }
    }

    /// <summary>Retrieve a secret value by name — displays the stored value</summary>
    [HttpGet("{secretName}")]
    [ProducesResponseType<GetSecretResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetSecret(string secretName, CancellationToken cancellationToken)
    {
        try
        {
            var result = await secretsService.GetSecretAsync(secretName, cancellationToken);
            return Ok(result);
        }
        catch (Amazon.SecretsManager.Model.ResourceNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = $"Secret '{secretName}' not found." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to retrieve secret: {SecretName}", secretName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to retrieve secret.", Detail = ex.Message });
        }
    }

    /// <summary>List all secrets stored in Secrets Manager (LocalStack)</summary>
    [HttpGet]
    [ProducesResponseType<List<SecretListItem>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> ListSecrets(CancellationToken cancellationToken)
    {
        try
        {
            var secrets = await secretsService.ListSecretsAsync(cancellationToken);
            return Ok(secrets);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to list secrets");
            return StatusCode(500, new ProblemDetails { Title = "Failed to list secrets.", Detail = ex.Message });
        }
    }

    /// <summary>Update the value of an existing secret</summary>
    [HttpPut("{secretName}")]
    [ProducesResponseType<CreateSecretResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateSecret(
        string secretName,
        [FromBody] UpdateSecretValueRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NewValue))
            return BadRequest(new ProblemDetails { Title = "NewValue is required." });

        try
        {
            var result = await secretsService.UpdateSecretAsync(secretName, request.NewValue, cancellationToken);
            return Ok(result);
        }
        catch (Amazon.SecretsManager.Model.ResourceNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = $"Secret '{secretName}' not found." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to update secret: {SecretName}", secretName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to update secret.", Detail = ex.Message });
        }
    }

    /// <summary>Delete a secret from Secrets Manager (LocalStack)</summary>
    [HttpDelete("{secretName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteSecret(
        string secretName,
        [FromQuery] bool forceDelete = true,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await secretsService.DeleteSecretAsync(secretName, forceDelete, cancellationToken);
            return NoContent();
        }
        catch (Amazon.SecretsManager.Model.ResourceNotFoundException)
        {
            return NotFound(new ProblemDetails { Title = $"Secret '{secretName}' not found." });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to delete secret: {SecretName}", secretName);
            return StatusCode(500, new ProblemDetails { Title = "Failed to delete secret.", Detail = ex.Message });
        }
    }
}
