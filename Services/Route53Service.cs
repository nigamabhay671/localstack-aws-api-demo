using Amazon.Route53;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class Route53Service(IAmazonRoute53 r53, ILogger<Route53Service> logger) : IRoute53Service
{
    public async Task<HostedZoneInfo> CreateHostedZoneAsync(CreateHostedZoneRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating hosted zone: {Name}", request.Name);
        var r = await r53.CreateHostedZoneAsync(new Amazon.Route53.Model.CreateHostedZoneRequest
        {
            Name            = request.Name,
            CallerReference = Guid.NewGuid().ToString(),
            HostedZoneConfig = new Amazon.Route53.Model.HostedZoneConfig
            {
                Comment     = request.Comment,
                PrivateZone = request.IsPrivate
            }
        }, ct);
        var z = r.HostedZone;
        return new HostedZoneInfo(z.Id, z.Name, z.Config.PrivateZone, (int)z.ResourceRecordSetCount, z.Config.Comment);
    }

    public async Task<List<HostedZoneInfo>> ListHostedZonesAsync(CancellationToken ct = default)
    {
        var r = await r53.ListHostedZonesAsync(ct);
        return r.HostedZones.Select(z => new HostedZoneInfo(z.Id, z.Name, z.Config.PrivateZone, (int)z.ResourceRecordSetCount, z.Config.Comment)).ToList();
    }

    public async Task<List<DnsRecordInfo>> ListRecordsAsync(string hostedZoneId, CancellationToken ct = default)
    {
        var r = await r53.ListResourceRecordSetsAsync(new Amazon.Route53.Model.ListResourceRecordSetsRequest
        {
            HostedZoneId = hostedZoneId
        }, ct);
        return r.ResourceRecordSets.Select(rs => new DnsRecordInfo(
            rs.Name,
            rs.Type?.Value ?? "",
            rs.TTL,
            rs.ResourceRecords.Select(v => v.Value).ToList())).ToList();
    }

    public async Task UpsertRecordAsync(UpsertDnsRecordRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Upserting DNS record {Name} {Type}", request.Name, request.Type);
        await r53.ChangeResourceRecordSetsAsync(new Amazon.Route53.Model.ChangeResourceRecordSetsRequest
        {
            HostedZoneId = request.HostedZoneId,
            ChangeBatch  = new Amazon.Route53.Model.ChangeBatch
            {
                Comment = request.Comment,
                Changes = [new Amazon.Route53.Model.Change
                {
                    Action = Amazon.Route53.ChangeAction.UPSERT,
                    ResourceRecordSet = new Amazon.Route53.Model.ResourceRecordSet
                    {
                        Name            = request.Name,
                        Type            = Amazon.Route53.RRType.FindValue(request.Type),
                        TTL             = request.Ttl,
                        ResourceRecords = request.Values.Select(v => new Amazon.Route53.Model.ResourceRecord { Value = v }).ToList()
                    }
                }]
            }
        }, ct);
    }

    public async Task DeleteHostedZoneAsync(string hostedZoneId, CancellationToken ct = default)
    {
        await r53.DeleteHostedZoneAsync(new Amazon.Route53.Model.DeleteHostedZoneRequest
        {
            Id = hostedZoneId
        }, ct);
    }
}
