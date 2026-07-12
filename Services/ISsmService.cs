using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISsmService
{
    Task PutParameterAsync(PutSsmParameterRequest request, CancellationToken ct = default);
    Task<SsmParameterInfo> GetParameterAsync(string name, bool decrypt = true, CancellationToken ct = default);
    Task<List<SsmParameterInfo>> GetParametersByPathAsync(GetSsmParametersByPathRequest request, CancellationToken ct = default);
    Task<List<SsmParameterSummary>> ListParametersAsync(CancellationToken ct = default);
    Task DeleteParameterAsync(string name, CancellationToken ct = default);
}
