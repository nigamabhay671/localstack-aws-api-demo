using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ILocalStackHealthService
{
    Task<LocalStackHealthResponse> GetHealthAsync(CancellationToken cancellationToken = default);
    Task<bool> IsServiceHealthyAsync(string serviceName, CancellationToken cancellationToken = default);
}
