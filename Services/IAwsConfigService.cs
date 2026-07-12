using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface IAwsConfigService
{
    Task<AwsConfigRuleInfo> PutConfigRuleAsync(AwsConfigRuleRequest request, CancellationToken ct = default);
    Task<List<AwsConfigRuleInfo>> ListConfigRulesAsync(CancellationToken ct = default);
    Task<List<ConfigComplianceSummary>> GetComplianceSummaryAsync(CancellationToken ct = default);
    Task<List<ConfigResourceInfo>> ListDiscoveredResourcesAsync(ListDiscoveredResourcesRequest request, CancellationToken ct = default);
    Task DeleteConfigRuleAsync(string configRuleName, CancellationToken ct = default);
}
