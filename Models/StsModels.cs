namespace LocalStackApp.Models;

public record CallerIdentityResponse(string UserId, string Account, string Arn);
public record AssumeRoleRequest(string RoleArn, string RoleSessionName, int DurationSeconds = 3600);
public record AssumedRoleCredentials(string AccessKeyId, string SecretAccessKey, string SessionToken, DateTime Expiration);
public record AssumeRoleResponse(AssumedRoleCredentials Credentials, string AssumedRoleArn);
