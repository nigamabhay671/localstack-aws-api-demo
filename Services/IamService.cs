using Amazon.IdentityManagement;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class IamService(IAmazonIdentityManagementService iam, ILogger<IamService> logger) : IIamService
{
    public async Task<IamUserInfo> CreateUserAsync(CreateIamUserRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating IAM user: {User}", request.UserName);
        var r = await iam.CreateUserAsync(new Amazon.IdentityManagement.Model.CreateUserRequest
        {
            UserName = request.UserName,
            Path     = request.Path
        }, ct);
        var u = r.User;
        return new IamUserInfo(u.UserId, u.UserName, u.Arn, u.CreateDate);
    }

    public async Task<List<IamUserInfo>> ListUsersAsync(CancellationToken ct = default)
    {
        var r = await iam.ListUsersAsync(ct);
        return r.Users.Select(u => new IamUserInfo(u.UserId, u.UserName, u.Arn, u.CreateDate)).ToList();
    }

    public async Task<IamRoleInfo> CreateRoleAsync(CreateIamRoleRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating IAM role: {Role}", request.RoleName);
        var r = await iam.CreateRoleAsync(new Amazon.IdentityManagement.Model.CreateRoleRequest
        {
            RoleName                 = request.RoleName,
            AssumeRolePolicyDocument = request.AssumeRolePolicyDocument,
            Description              = request.Description
        }, ct);
        var role = r.Role;
        return new IamRoleInfo(role.RoleId, role.RoleName, role.Arn, role.Description, role.CreateDate);
    }

    public async Task<List<IamRoleInfo>> ListRolesAsync(CancellationToken ct = default)
    {
        var r = await iam.ListRolesAsync(ct);
        return r.Roles.Select(role => new IamRoleInfo(role.RoleId, role.RoleName, role.Arn, role.Description, role.CreateDate)).ToList();
    }

    public async Task<IamPolicyInfo> CreatePolicyAsync(CreateIamPolicyRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating IAM policy: {Policy}", request.PolicyName);
        var r = await iam.CreatePolicyAsync(new Amazon.IdentityManagement.Model.CreatePolicyRequest
        {
            PolicyName     = request.PolicyName,
            PolicyDocument = request.PolicyDocument,
            Description    = request.Description
        }, ct);
        var p = r.Policy;
        return new IamPolicyInfo(p.PolicyId, p.PolicyName, p.Arn, p.AttachmentCount);
    }

    public async Task<List<IamPolicyInfo>> ListPoliciesAsync(bool localOnly = true, CancellationToken ct = default)
    {
        var r = await iam.ListPoliciesAsync(new Amazon.IdentityManagement.Model.ListPoliciesRequest
        {
            Scope = localOnly ? Amazon.IdentityManagement.PolicyScopeType.Local : Amazon.IdentityManagement.PolicyScopeType.All
        }, ct);
        return r.Policies.Select(p => new IamPolicyInfo(p.PolicyId, p.PolicyName, p.Arn, p.AttachmentCount)).ToList();
    }

    public async Task AttachRolePolicyAsync(AttachRolePolicyRequest request, CancellationToken ct = default)
    {
        await iam.AttachRolePolicyAsync(new Amazon.IdentityManagement.Model.AttachRolePolicyRequest
        {
            RoleName  = request.RoleName,
            PolicyArn = request.PolicyArn
        }, ct);
    }

    public async Task<IamAccessKeyInfo> CreateAccessKeyAsync(CreateAccessKeyRequest request, CancellationToken ct = default)
    {
        var r = await iam.CreateAccessKeyAsync(new Amazon.IdentityManagement.Model.CreateAccessKeyRequest
        {
            UserName = request.UserName
        }, ct);
        var k = r.AccessKey;
        return new IamAccessKeyInfo(k.AccessKeyId, k.SecretAccessKey, k.UserName, k.Status?.Value ?? "Active");
    }
}
