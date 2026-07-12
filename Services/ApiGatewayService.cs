using Amazon.APIGateway;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class ApiGatewayService(IAmazonAPIGateway apigw, ILogger<ApiGatewayService> logger) : IApiGatewayService
{
    public async Task<RestApiInfo> CreateRestApiAsync(CreateRestApiRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating REST API: {Name}", request.Name);
        var r = await apigw.CreateRestApiAsync(new Amazon.APIGateway.Model.CreateRestApiRequest
        {
            Name        = request.Name,
            Description = request.Description,
            EndpointConfiguration = new Amazon.APIGateway.Model.EndpointConfiguration
            {
                Types = [Amazon.APIGateway.EndpointType.FindValue(request.EndpointType)]
            }
        }, ct);
        return new RestApiInfo(r.Id, r.Name, r.Description, r.CreatedDate);
    }

    public async Task<List<RestApiInfo>> ListRestApisAsync(CancellationToken ct = default)
    {
        var r = await apigw.GetRestApisAsync(new Amazon.APIGateway.Model.GetRestApisRequest(), ct);
        return r.Items.Select(a => new RestApiInfo(a.Id, a.Name, a.Description, a.CreatedDate)).ToList();
    }

    public async Task<List<ApiResourceInfo>> ListResourcesAsync(string restApiId, CancellationToken ct = default)
    {
        var r = await apigw.GetResourcesAsync(new Amazon.APIGateway.Model.GetResourcesRequest { RestApiId = restApiId }, ct);
        return r.Items.Select(res => new ApiResourceInfo(res.Id, res.PathPart, res.Path, res.ParentId)).ToList();
    }

    public async Task<ApiResourceInfo> CreateResourceAsync(CreateApiResourceRequest request, CancellationToken ct = default)
    {
        var r = await apigw.CreateResourceAsync(new Amazon.APIGateway.Model.CreateResourceRequest
        {
            RestApiId = request.RestApiId,
            ParentId  = request.ParentId,
            PathPart  = request.PathPart
        }, ct);
        return new ApiResourceInfo(r.Id, r.PathPart, r.Path, r.ParentId);
    }

    public async Task<ApiDeploymentInfo> CreateDeploymentAsync(CreateDeploymentRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Deploying API {Id} to stage {Stage}", request.RestApiId, request.StageName);
        var r = await apigw.CreateDeploymentAsync(new Amazon.APIGateway.Model.CreateDeploymentRequest
        {
            RestApiId   = request.RestApiId,
            StageName   = request.StageName,
            Description = request.Description
        }, ct);
        return new ApiDeploymentInfo(r.Id, r.Description, r.CreatedDate);
    }

    public async Task DeleteRestApiAsync(string restApiId, CancellationToken ct = default)
    {
        await apigw.DeleteRestApiAsync(new Amazon.APIGateway.Model.DeleteRestApiRequest { RestApiId = restApiId }, ct);
    }
}
