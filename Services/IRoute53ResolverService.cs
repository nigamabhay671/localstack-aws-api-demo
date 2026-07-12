using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface IRoute53ResolverService
{
    Task<ResolverEndpointInfo> CreateResolverEndpointAsync(CreateResolverEndpointRequest request, CancellationToken ct = default);
    Task<List<ResolverEndpointInfo>> ListResolverEndpointsAsync(CancellationToken ct = default);
    Task<ResolverRuleInfo> CreateResolverRuleAsync(CreateResolverRuleRequest request, CancellationToken ct = default);
    Task<List<ResolverRuleInfo>> ListResolverRulesAsync(CancellationToken ct = default);
    Task DeleteResolverEndpointAsync(string resolverEndpointId, CancellationToken ct = default);
}
