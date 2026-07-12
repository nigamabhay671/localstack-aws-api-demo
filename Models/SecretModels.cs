namespace LocalStackApp.Models;

public record CreateSecretRequest(
    string SecretName,
    string SecretValue,
    string? Description = null);

public record UpdateSecretValueRequest(string NewValue);

public record CreateSecretResponse(
    string SecretArn,
    string SecretName,
    string VersionId);

public record GetSecretResponse(
    string SecretName,
    string SecretValue,
    string? Arn,
    DateTime? CreatedDate);

public record SecretListItem(
    string Name,
    string? Arn,
    DateTime? CreatedDate,
    DateTime? LastChangedDate);
