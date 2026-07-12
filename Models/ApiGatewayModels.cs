namespace LocalStackApp.Models;

public record CreateRestApiRequest(string Name, string? Description = null, string EndpointType = "REGIONAL");
public record RestApiInfo(string Id, string? Name, string? Description, DateTime? CreatedDate);
public record CreateApiResourceRequest(string RestApiId, string ParentId, string PathPart);
public record ApiResourceInfo(string Id, string? PathPart, string? Path, string? ParentId);
public record CreateApiMethodRequest(string RestApiId, string ResourceId, string HttpMethod, string AuthorizationType = "NONE");
public record CreateApiIntegrationRequest(string RestApiId, string ResourceId, string HttpMethod, string Type, string? Uri = null);
public record CreateDeploymentRequest(string RestApiId, string StageName, string? Description = null);
public record ApiDeploymentInfo(string Id, string? Description, DateTime? CreatedDate);
