namespace LocalStackApp.Models;

public record AwsConfigRuleRequest(string ConfigRuleName, string Source, string? Description = null);
public record AwsConfigRuleInfo(string ConfigRuleName, string? ConfigRuleArn, string? ConfigRuleState, string? Description);
public record ConfigComplianceSummary(string ConfigRuleName, string? ComplianceType, int? CompliantResourceCount, int? NonCompliantResourceCount);
public record ConfigResourceInfo(string ResourceType, string ResourceId, string? ResourceName, string? ConfigurationItemStatus);
public record ListDiscoveredResourcesRequest(string ResourceType, int Limit = 100);
