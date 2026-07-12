using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IOpenSearchService
{
    Task<OpenSearchDomainInfo> CreateDomainAsync(CreateOpenSearchDomainRequest request, CancellationToken ct = default);
    Task<List<OpenSearchDomainInfo>> ListDomainsAsync(CancellationToken ct = default);
    Task<OpenSearchDomainInfo> DescribeDomainAsync(string domainName, CancellationToken ct = default);
    Task DeleteDomainAsync(string domainName, CancellationToken ct = default);
}

public interface IElasticsearchService
{
    Task<EsDomainInfo> CreateDomainAsync(CreateEsDomainRequest request, CancellationToken ct = default);
    Task<List<EsDomainInfo>> ListDomainsAsync(CancellationToken ct = default);
    Task<EsDomainInfo> DescribeDomainAsync(string domainName, CancellationToken ct = default);
    Task DeleteDomainAsync(string domainName, CancellationToken ct = default);
}
