using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IKmsService
{
    Task<KmsKeyInfo> CreateKeyAsync(CreateKmsKeyRequest request, CancellationToken ct = default);
    Task<List<KmsKeyInfo>> ListKeysAsync(CancellationToken ct = default);
    Task<KmsKeyInfo> DescribeKeyAsync(string keyId, CancellationToken ct = default);
    Task<KmsEncryptResponse> EncryptAsync(KmsEncryptRequest request, CancellationToken ct = default);
    Task<KmsDecryptResponse> DecryptAsync(KmsDecryptRequest request, CancellationToken ct = default);
    Task<KmsGenerateDataKeyResponse> GenerateDataKeyAsync(KmsGenerateDataKeyRequest request, CancellationToken ct = default);
    Task CreateAliasAsync(KmsCreateAliasRequest request, CancellationToken ct = default);
}
