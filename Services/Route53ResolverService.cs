using Amazon.Route53Resolver;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class Route53ResolverService(IAmazonRoute53Resolver resolver, ILogger<Route53ResolverService> logger) : IRoute53ResolverService
{
    public async Task<ResolverEndpointInfo> CreateResolverEndpointAsync(CreateResolverEndpointRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating resolver endpoint: {Name}", request.Name);
        var r = await resolver.CreateResolverEndpointAsync(new Amazon.Route53Resolver.Model.CreateResolverEndpointRequest
        {
            Name             = request.Name,
            Direction        = Amazon.Route53Resolver.ResolverEndpointDirection.FindValue(request.Direction),
            SecurityGroupIds = [request.SecurityGroupId],
            IpAddresses      = request.SubnetIds.Select(s => new Amazon.Route53Resolver.Model.IpAddressRequest { SubnetId = s }).ToList(),
            CreatorRequestId = Guid.NewGuid().ToString()
        }, ct);
        var e = r.ResolverEndpoint;
        return new ResolverEndpointInfo(e.Id, e.Name, e.Direction?.Value, e.Status?.Value, e.HostVPCId);
    }

    public async Task<List<ResolverEndpointInfo>> ListResolverEndpointsAsync(CancellationToken ct = default)
    {
        var r = await resolver.ListResolverEndpointsAsync(new Amazon.Route53Resolver.Model.ListResolverEndpointsRequest(), ct);
        return r.ResolverEndpoints.Select(e => new ResolverEndpointInfo(e.Id, e.Name, e.Direction?.Value, e.Status?.Value, e.HostVPCId)).ToList();
    }

    public async Task<ResolverRuleInfo> CreateResolverRuleAsync(CreateResolverRuleRequest request, CancellationToken ct = default)
    {
        var req = new Amazon.Route53Resolver.Model.CreateResolverRuleRequest
        {
            Name             = request.Name,
            RuleType         = Amazon.Route53Resolver.RuleTypeOption.FindValue(request.RuleType),
            DomainName       = request.DomainName,
            CreatorRequestId = Guid.NewGuid().ToString()
        };
        if (request.ResolverEndpointId is not null) req.ResolverEndpointId = request.ResolverEndpointId;
        var r = await resolver.CreateResolverRuleAsync(req, ct);
        var rule = r.ResolverRule;
        return new ResolverRuleInfo(rule.Id, rule.Name, rule.RuleType?.Value, rule.DomainName, rule.Status?.Value);
    }

    public async Task<List<ResolverRuleInfo>> ListResolverRulesAsync(CancellationToken ct = default)
    {
        var r = await resolver.ListResolverRulesAsync(new Amazon.Route53Resolver.Model.ListResolverRulesRequest(), ct);
        return r.ResolverRules.Select(rule => new ResolverRuleInfo(rule.Id, rule.Name, rule.RuleType?.Value, rule.DomainName, rule.Status?.Value)).ToList();
    }

    public async Task DeleteResolverEndpointAsync(string resolverEndpointId, CancellationToken ct = default)
    {
        await resolver.DeleteResolverEndpointAsync(new Amazon.Route53Resolver.Model.DeleteResolverEndpointRequest
        {
            ResolverEndpointId = resolverEndpointId
        }, ct);
    }
}
