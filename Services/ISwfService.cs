using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface ISwfService
{
    Task<SwfDomainInfo> RegisterDomainAsync(RegisterSwfDomainRequest request, CancellationToken ct = default);
    Task<List<SwfDomainInfo>> ListDomainsAsync(CancellationToken ct = default);
    Task<SwfActivityTypeInfo> RegisterActivityTypeAsync(RegisterSwfActivityRequest request, CancellationToken ct = default);
    Task<List<SwfActivityTypeInfo>> ListActivityTypesAsync(string domain, CancellationToken ct = default);
}
