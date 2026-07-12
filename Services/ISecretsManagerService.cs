using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISecretsManagerService
{
    Task<CreateSecretResponse> CreateSecretAsync(CreateSecretRequest request, CancellationToken cancellationToken = default);
    Task<GetSecretResponse> GetSecretAsync(string secretName, CancellationToken cancellationToken = default);
    Task<List<SecretListItem>> ListSecretsAsync(CancellationToken cancellationToken = default);
    Task<CreateSecretResponse> UpdateSecretAsync(string secretName, string newValue, CancellationToken cancellationToken = default);
    Task DeleteSecretAsync(string secretName, bool forceDelete = true, CancellationToken cancellationToken = default);
}
