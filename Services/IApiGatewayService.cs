using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IApiGatewayService
{
    Task<RestApiInfo> CreateRestApiAsync(CreateRestApiRequest request, CancellationToken ct = default);
    Task<List<RestApiInfo>> ListRestApisAsync(CancellationToken ct = default);
    Task<List<ApiResourceInfo>> ListResourcesAsync(string restApiId, CancellationToken ct = default);
    Task<ApiResourceInfo> CreateResourceAsync(CreateApiResourceRequest request, CancellationToken ct = default);
    Task<ApiDeploymentInfo> CreateDeploymentAsync(CreateDeploymentRequest request, CancellationToken ct = default);
    Task DeleteRestApiAsync(string restApiId, CancellationToken ct = default);
}
