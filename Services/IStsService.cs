using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IStsService
{
    Task<CallerIdentityResponse> GetCallerIdentityAsync(CancellationToken ct = default);
    Task<AssumeRoleResponse> AssumeRoleAsync(AssumeRoleRequest request, CancellationToken ct = default);
}
