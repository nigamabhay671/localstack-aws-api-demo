using Amazon.KeyManagementService;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class KmsService(IAmazonKeyManagementService kms, ILogger<KmsService> logger) : IKmsService
{
    public async Task<KmsKeyInfo> CreateKeyAsync(CreateKmsKeyRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating KMS key");
        var r = await kms.CreateKeyAsync(new Amazon.KeyManagementService.Model.CreateKeyRequest
        {
            Description = request.Description,
            KeyUsage    = Amazon.KeyManagementService.KeyUsageType.FindValue(request.KeyUsage),
            Policy      = request.Policy
        }, ct);
        var m = r.KeyMetadata;
        return new KmsKeyInfo(m.KeyId, m.Arn, m.Description, m.KeyState?.Value);
    }

    public async Task<List<KmsKeyInfo>> ListKeysAsync(CancellationToken ct = default)
    {
        var r = await kms.ListKeysAsync(new Amazon.KeyManagementService.Model.ListKeysRequest(), ct);
        return r.Keys.Select(k => new KmsKeyInfo(k.KeyId, k.KeyArn, null, null)).ToList();
    }

    public async Task<KmsKeyInfo> DescribeKeyAsync(string keyId, CancellationToken ct = default)
    {
        var r = await kms.DescribeKeyAsync(new Amazon.KeyManagementService.Model.DescribeKeyRequest { KeyId = keyId }, ct);
        var m = r.KeyMetadata;
        return new KmsKeyInfo(m.KeyId, m.Arn, m.Description, m.KeyState?.Value);
    }

    public async Task<KmsEncryptResponse> EncryptAsync(KmsEncryptRequest request, CancellationToken ct = default)
    {
        var plaintext = new MemoryStream(Convert.FromBase64String(request.PlaintextBase64));
        var r = await kms.EncryptAsync(new Amazon.KeyManagementService.Model.EncryptRequest
        {
            KeyId     = request.KeyId,
            Plaintext = plaintext
        }, ct);
        return new KmsEncryptResponse(Convert.ToBase64String(r.CiphertextBlob.ToArray()), r.KeyId);
    }

    public async Task<KmsDecryptResponse> DecryptAsync(KmsDecryptRequest request, CancellationToken ct = default)
    {
        var ciphertext = new MemoryStream(Convert.FromBase64String(request.CiphertextBase64));
        var req = new Amazon.KeyManagementService.Model.DecryptRequest { CiphertextBlob = ciphertext };
        if (request.KeyId is not null) req.KeyId = request.KeyId;
        var r = await kms.DecryptAsync(req, ct);
        return new KmsDecryptResponse(Convert.ToBase64String(r.Plaintext.ToArray()), r.KeyId);
    }

    public async Task<KmsGenerateDataKeyResponse> GenerateDataKeyAsync(KmsGenerateDataKeyRequest request, CancellationToken ct = default)
    {
        var r = await kms.GenerateDataKeyAsync(new Amazon.KeyManagementService.Model.GenerateDataKeyRequest
        {
            KeyId   = request.KeyId,
            KeySpec = Amazon.KeyManagementService.DataKeySpec.FindValue(request.KeySpec)
        }, ct);
        return new KmsGenerateDataKeyResponse(
            Convert.ToBase64String(r.Plaintext.ToArray()),
            Convert.ToBase64String(r.CiphertextBlob.ToArray()),
            r.KeyId);
    }

    public async Task CreateAliasAsync(KmsCreateAliasRequest request, CancellationToken ct = default)
    {
        await kms.CreateAliasAsync(new Amazon.KeyManagementService.Model.CreateAliasRequest
        {
            AliasName    = request.AliasName.StartsWith("alias/") ? request.AliasName : $"alias/{request.AliasName}",
            TargetKeyId  = request.TargetKeyId
        }, ct);
    }
}
