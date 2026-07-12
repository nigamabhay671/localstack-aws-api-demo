namespace LocalStackApp.Models;

public record CreateHostedZoneRequest(string Name, bool IsPrivate = false, string? Comment = null);
public record HostedZoneInfo(string Id, string Name, bool PrivateZone, int ResourceRecordSetCount, string? Comment);
public record UpsertDnsRecordRequest(string HostedZoneId, string Name, string Type, long Ttl, List<string> Values, string? Comment = null);
public record DnsRecordInfo(string Name, string Type, long Ttl, List<string> Values);
