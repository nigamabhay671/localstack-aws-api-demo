using Amazon.OpenSearchService;
using Amazon.Elasticsearch;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class OpenSearchService(IAmazonOpenSearchService os, ILogger<OpenSearchService> logger) : IOpenSearchService
{
    public async Task<OpenSearchDomainInfo> CreateDomainAsync(CreateOpenSearchDomainRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating OpenSearch domain: {Name}", request.DomainName);
        var r = await os.CreateDomainAsync(new Amazon.OpenSearchService.Model.CreateDomainRequest
        {
            DomainName    = request.DomainName,
            EngineVersion = request.EngineVersion,
            ClusterConfig = new Amazon.OpenSearchService.Model.ClusterConfig
            {
                InstanceCount = request.DataNodeCount,
                InstanceType  = Amazon.OpenSearchService.OpenSearchPartitionInstanceType.FindValue(request.InstanceType)
            }
        }, ct);
        var d = r.DomainStatus;
        return new OpenSearchDomainInfo(d.DomainId, d.DomainName, d.ARN, d.EngineVersion, d.Endpoints?.GetValueOrDefault("vpc"), d.Processing == true ? "PROCESSING" : "ACTIVE");
    }

    public async Task<List<OpenSearchDomainInfo>> ListDomainsAsync(CancellationToken ct = default)
    {
        var r = await os.ListDomainNamesAsync(new Amazon.OpenSearchService.Model.ListDomainNamesRequest(), ct);
        return r.DomainNames.Select(d => new OpenSearchDomainInfo("", d.DomainName, null, d.EngineType?.Value, null, null)).ToList();
    }

    public async Task<OpenSearchDomainInfo> DescribeDomainAsync(string domainName, CancellationToken ct = default)
    {
        var r = await os.DescribeDomainAsync(new Amazon.OpenSearchService.Model.DescribeDomainRequest { DomainName = domainName }, ct);
        var d = r.DomainStatus;
        return new OpenSearchDomainInfo(d.DomainId, d.DomainName, d.ARN, d.EngineVersion, d.Endpoints?.GetValueOrDefault("vpc"), d.Processing == true ? "PROCESSING" : "ACTIVE");
    }

    public async Task DeleteDomainAsync(string domainName, CancellationToken ct = default)
    {
        await os.DeleteDomainAsync(new Amazon.OpenSearchService.Model.DeleteDomainRequest { DomainName = domainName }, ct);
    }
}

public class ElasticsearchService(IAmazonElasticsearch es, ILogger<ElasticsearchService> logger) : IElasticsearchService
{
    public async Task<EsDomainInfo> CreateDomainAsync(CreateEsDomainRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating ES domain: {Name}", request.DomainName);
        var r = await es.CreateElasticsearchDomainAsync(new Amazon.Elasticsearch.Model.CreateElasticsearchDomainRequest
        {
            DomainName              = request.DomainName,
            ElasticsearchVersion    = request.ElasticsearchVersion,
            ElasticsearchClusterConfig = new Amazon.Elasticsearch.Model.ElasticsearchClusterConfig
            {
                InstanceCount = request.DataNodeCount,
                InstanceType  = Amazon.Elasticsearch.ESPartitionInstanceType.FindValue(request.InstanceType)
            }
        }, ct);
        var d = r.DomainStatus;
        return new EsDomainInfo(d.DomainId, d.DomainName, d.ARN, d.ElasticsearchVersion, d.Endpoints?.GetValueOrDefault("vpc"));
    }

    public async Task<List<EsDomainInfo>> ListDomainsAsync(CancellationToken ct = default)
    {
        var r = await es.ListDomainNamesAsync(new Amazon.Elasticsearch.Model.ListDomainNamesRequest(), ct);
        return r.DomainNames.Select(d => new EsDomainInfo("", d.DomainName, null, null, null)).ToList();
    }

    public async Task<EsDomainInfo> DescribeDomainAsync(string domainName, CancellationToken ct = default)
    {
        var r = await es.DescribeElasticsearchDomainAsync(new Amazon.Elasticsearch.Model.DescribeElasticsearchDomainRequest { DomainName = domainName }, ct);
        var d = r.DomainStatus;
        return new EsDomainInfo(d.DomainId, d.DomainName, d.ARN, d.ElasticsearchVersion, d.Endpoints?.GetValueOrDefault("vpc"));
    }

    public async Task DeleteDomainAsync(string domainName, CancellationToken ct = default)
    {
        await es.DeleteElasticsearchDomainAsync(new Amazon.Elasticsearch.Model.DeleteElasticsearchDomainRequest { DomainName = domainName }, ct);
    }
}
