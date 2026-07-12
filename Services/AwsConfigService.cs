using Amazon.ConfigService;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class AwsConfigService(IAmazonConfigService config, ILogger<AwsConfigService> logger) : IAwsConfigService
{
    public async Task<AwsConfigRuleInfo> PutConfigRuleAsync(AwsConfigRuleRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Putting Config rule: {Name}", request.ConfigRuleName);
        await config.PutConfigRuleAsync(new Amazon.ConfigService.Model.PutConfigRuleRequest
        {
            ConfigRule = new Amazon.ConfigService.Model.ConfigRule
            {
                ConfigRuleName = request.ConfigRuleName,
                Description    = request.Description,
                Source         = new Amazon.ConfigService.Model.Source
                {
                    Owner            = Amazon.ConfigService.Owner.CUSTOM_LAMBDA,
                    SourceIdentifier = request.Source
                }
            }
        }, ct);
        return new AwsConfigRuleInfo(request.ConfigRuleName, null, "ACTIVE", request.Description);
    }

    public async Task<List<AwsConfigRuleInfo>> ListConfigRulesAsync(CancellationToken ct = default)
    {
        var r = await config.DescribeConfigRulesAsync(new Amazon.ConfigService.Model.DescribeConfigRulesRequest(), ct);
        return r.ConfigRules.Select(c => new AwsConfigRuleInfo(c.ConfigRuleName, c.ConfigRuleArn, c.ConfigRuleState?.Value, c.Description)).ToList();
    }

    public async Task<List<ConfigComplianceSummary>> GetComplianceSummaryAsync(CancellationToken ct = default)
    {
        var r = await config.DescribeComplianceByConfigRuleAsync(
            new Amazon.ConfigService.Model.DescribeComplianceByConfigRuleRequest(), ct);
        return r.ComplianceByConfigRules.Select(s => new ConfigComplianceSummary(
            s.ConfigRuleName,
            s.Compliance?.ComplianceType?.Value,
            null,
            null)).ToList();
    }

    public async Task<List<ConfigResourceInfo>> ListDiscoveredResourcesAsync(ListDiscoveredResourcesRequest request, CancellationToken ct = default)
    {
        var r = await config.ListDiscoveredResourcesAsync(new Amazon.ConfigService.Model.ListDiscoveredResourcesRequest
        {
            ResourceType = Amazon.ConfigService.ResourceType.FindValue(request.ResourceType),
            Limit        = request.Limit
        }, ct);
        return r.ResourceIdentifiers.Select(ri => new ConfigResourceInfo(ri.ResourceType?.Value ?? "", ri.ResourceId, ri.ResourceName, null)).ToList();
    }

    public async Task DeleteConfigRuleAsync(string configRuleName, CancellationToken ct = default)
    {
        await config.DeleteConfigRuleAsync(new Amazon.ConfigService.Model.DeleteConfigRuleRequest
        {
            ConfigRuleName = configRuleName
        }, ct);
    }
}
