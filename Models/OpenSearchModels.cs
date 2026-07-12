namespace LocalStackApp.Models;

public record CreateOpenSearchDomainRequest(string DomainName, string EngineVersion = "OpenSearch_2.11", int DataNodeCount = 1, string InstanceType = "t3.small.search");
public record OpenSearchDomainInfo(string DomainId, string DomainName, string? ARN, string? EngineVersion, string? Endpoint, string? Status);
public record CreateEsDomainRequest(string DomainName, string ElasticsearchVersion = "7.10", int DataNodeCount = 1, string InstanceType = "t3.small.elasticsearch");
public record EsDomainInfo(string DomainId, string DomainName, string? ARN, string? ElasticsearchVersion, string? Endpoint);
