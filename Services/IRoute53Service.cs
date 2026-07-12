using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IRoute53Service
{
    Task<HostedZoneInfo> CreateHostedZoneAsync(CreateHostedZoneRequest request, CancellationToken ct = default);
    Task<List<HostedZoneInfo>> ListHostedZonesAsync(CancellationToken ct = default);
    Task<List<DnsRecordInfo>> ListRecordsAsync(string hostedZoneId, CancellationToken ct = default);
    Task UpsertRecordAsync(UpsertDnsRecordRequest request, CancellationToken ct = default);
    Task DeleteHostedZoneAsync(string hostedZoneId, CancellationToken ct = default);
}
