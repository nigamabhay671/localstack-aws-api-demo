namespace LocalStackApp.Models;

public record CreateCfStackRequest(string StackName, string TemplateBody, Dictionary<string, string>? Parameters = null, List<string>? Capabilities = null);
public record CfStackInfo(string StackId, string StackName, string? StackStatus, string? Description, DateTime? CreationTime);
public record CfStackResource(string LogicalResourceId, string? PhysicalResourceId, string? ResourceType, string? ResourceStatus);
public record CfStackOutput(string OutputKey, string? OutputValue, string? Description);
