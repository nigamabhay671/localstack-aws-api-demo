namespace LocalStackApp.Models;

public record CreateKmsKeyRequest(string? Description = null, string KeyUsage = "ENCRYPT_DECRYPT", string? Policy = null);
public record KmsKeyInfo(string KeyId, string? KeyArn, string? Description, string? KeyState);
public record KmsEncryptRequest(string KeyId, string PlaintextBase64);
public record KmsEncryptResponse(string CiphertextBase64, string KeyId);
public record KmsDecryptRequest(string CiphertextBase64, string? KeyId = null);
public record KmsDecryptResponse(string PlaintextBase64, string KeyId);
public record KmsGenerateDataKeyRequest(string KeyId, string KeySpec = "AES_256");
public record KmsGenerateDataKeyResponse(string PlaintextBase64, string CiphertextBase64, string KeyId);
public record KmsCreateAliasRequest(string AliasName, string TargetKeyId);
