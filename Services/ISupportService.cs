using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface ISupportService
{
    Task<List<SupportServiceInfo>> ListServicesAsync(string? language = "en", CancellationToken ct = default);
    Task<List<SupportCaseInfo>> ListCasesAsync(CancellationToken ct = default);
    Task<CreateSupportCaseResponse> CreateCaseAsync(CreateSupportCaseRequest request, CancellationToken ct = default);
}
