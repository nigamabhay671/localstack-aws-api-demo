using Amazon.SecretsManager;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SecretsManagerService(
    IAmazonSecretsManager secretsManager,
    ILogger<SecretsManagerService> logger) : ISecretsManagerService
{
    public async Task<CreateSecretResponse> CreateSecretAsync(
        CreateSecretRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating secret: {SecretName}", request.SecretName);

        var response = await secretsManager.CreateSecretAsync(new Amazon.SecretsManager.Model.CreateSecretRequest
        {
            Name         = request.SecretName,
            SecretString = request.SecretValue,
            Description  = request.Description ?? "Created via LocalStack Demo API"
        }, cancellationToken);

        return new CreateSecretResponse(response.ARN, response.Name, response.VersionId);
    }

    public async Task<GetSecretResponse> GetSecretAsync(
        string secretName,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Retrieving secret: {SecretName}", secretName);

        var response = await secretsManager.GetSecretValueAsync(new Amazon.SecretsManager.Model.GetSecretValueRequest
        {
            SecretId = secretName
        }, cancellationToken);

        return new GetSecretResponse(
            response.Name,
            response.SecretString,
            response.ARN,
            response.CreatedDate);
    }

    public async Task<List<SecretListItem>> ListSecretsAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Listing all secrets");

        var response = await secretsManager.ListSecretsAsync(new Amazon.SecretsManager.Model.ListSecretsRequest(), cancellationToken);

        return response.SecretList
            .Select(s => new SecretListItem(s.Name, s.ARN, s.CreatedDate, s.LastChangedDate))
            .ToList();
    }

    public async Task<CreateSecretResponse> UpdateSecretAsync(
        string secretName,
        string newValue,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Updating secret: {SecretName}", secretName);

        var response = await secretsManager.PutSecretValueAsync(new Amazon.SecretsManager.Model.PutSecretValueRequest
        {
            SecretId     = secretName,
            SecretString = newValue
        }, cancellationToken);

        return new CreateSecretResponse(response.ARN, response.Name, response.VersionId);
    }

    public async Task DeleteSecretAsync(
        string secretName,
        bool forceDelete = true,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting secret: {SecretName}", secretName);

        await secretsManager.DeleteSecretAsync(new Amazon.SecretsManager.Model.DeleteSecretRequest
        {
            SecretId                  = secretName,
            ForceDeleteWithoutRecovery = forceDelete
        }, cancellationToken);
    }
}
