namespace LocalStackApp.Models;

// ── Resource Groups ────────────────────────────────────────────────────────────
public record CreateResourceGroupRequest(string Name, string ResourceQuery, string? Description = null);
public record ResourceGroupInfo(string Name, string? GroupArn, string? Description);
public record ResourceGroupResource(string ResourceArn, string? ResourceType, string? Status);

// ── Resource Groups Tagging API ────────────────────────────────────────────────
public record TagResourcesRequest(List<string> ResourceArns, Dictionary<string, string> Tags);
public record TaggedResourceInfo(string ResourceArn, Dictionary<string, string>? Tags);
public record GetTaggedResourcesRequest(List<string>? TagFilters = null, List<string>? ResourceTypeFilters = null);
