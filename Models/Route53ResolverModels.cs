namespace LocalStackApp.Models;

public record CreateResolverEndpointRequest(string Name, string Direction, string SecurityGroupId, List<string> SubnetIds);
public record ResolverEndpointInfo(string Id, string? Name, string? Direction, string? Status, string? HostVpcId);
public record CreateResolverRuleRequest(string Name, string RuleType, string DomainName, string? ResolverEndpointId = null);
public record ResolverRuleInfo(string Id, string? Name, string? RuleType, string? DomainName, string? Status);
