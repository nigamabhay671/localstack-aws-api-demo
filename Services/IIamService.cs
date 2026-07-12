using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IIamService
{
    Task<IamUserInfo> CreateUserAsync(CreateIamUserRequest request, CancellationToken ct = default);
    Task<List<IamUserInfo>> ListUsersAsync(CancellationToken ct = default);
    Task<IamRoleInfo> CreateRoleAsync(CreateIamRoleRequest request, CancellationToken ct = default);
    Task<List<IamRoleInfo>> ListRolesAsync(CancellationToken ct = default);
    Task<IamPolicyInfo> CreatePolicyAsync(CreateIamPolicyRequest request, CancellationToken ct = default);
    Task<List<IamPolicyInfo>> ListPoliciesAsync(bool localOnly = true, CancellationToken ct = default);
    Task AttachRolePolicyAsync(AttachRolePolicyRequest request, CancellationToken ct = default);
    Task<IamAccessKeyInfo> CreateAccessKeyAsync(CreateAccessKeyRequest request, CancellationToken ct = default);
}
