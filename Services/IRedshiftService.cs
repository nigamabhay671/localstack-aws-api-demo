using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IRedshiftService
{
    Task<RedshiftClusterInfo> CreateClusterAsync(CreateRedshiftClusterRequest request, CancellationToken ct = default);
    Task<List<RedshiftClusterInfo>> ListClustersAsync(CancellationToken ct = default);
    Task<RedshiftClusterInfo> DescribeClusterAsync(string clusterIdentifier, CancellationToken ct = default);
    Task DeleteClusterAsync(string clusterIdentifier, bool skipFinalSnapshot = true, CancellationToken ct = default);
}
