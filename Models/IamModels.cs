namespace LocalStackApp.Models;

public record CreateIamUserRequest(string UserName, string? Path = null);
public record IamUserInfo(string UserId, string UserName, string? Arn, DateTime? CreateDate);
public record CreateIamRoleRequest(string RoleName, string AssumeRolePolicyDocument, string? Description = null);
public record IamRoleInfo(string RoleId, string RoleName, string? Arn, string? Description, DateTime? CreateDate);
public record CreateIamPolicyRequest(string PolicyName, string PolicyDocument, string? Description = null);
public record IamPolicyInfo(string PolicyId, string PolicyName, string? Arn, int? AttachmentCount);
public record AttachRolePolicyRequest(string RoleName, string PolicyArn);
public record CreateAccessKeyRequest(string UserName);
public record IamAccessKeyInfo(string AccessKeyId, string SecretAccessKey, string UserName, string Status);
