using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface IS3ControlService
{
    Task<S3AccessPointInfo> CreateAccessPointAsync(CreateS3AccessPointRequest request, CancellationToken ct = default);
    Task<List<S3AccessPointInfo>> ListAccessPointsAsync(string accountId, string? bucket = null, CancellationToken ct = default);
    Task DeleteAccessPointAsync(string accountId, string name, CancellationToken ct = default);
}
