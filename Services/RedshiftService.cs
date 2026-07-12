using Amazon.Redshift;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class RedshiftService(IAmazonRedshift redshift, ILogger<RedshiftService> logger) : IRedshiftService
{
    public async Task<RedshiftClusterInfo> CreateClusterAsync(CreateRedshiftClusterRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating Redshift cluster: {Id}", request.ClusterIdentifier);
        var r = await redshift.CreateClusterAsync(new Amazon.Redshift.Model.CreateClusterRequest
        {
            ClusterIdentifier  = request.ClusterIdentifier,
            NodeType           = request.NodeType,
            MasterUsername     = request.MasterUsername,
            MasterUserPassword = request.MasterUserPassword,
            NumberOfNodes      = request.NumberOfNodes,
            DBName             = request.DBName,
            ClusterType        = request.ClusterType
        }, ct);
        var c = r.Cluster;
        return new RedshiftClusterInfo(c.ClusterIdentifier, c.NodeType, c.ClusterStatus, c.DBName, c.Endpoint?.Address, c.Endpoint?.Port, c.NumberOfNodes, c.ClusterCreateTime);
    }

    public async Task<List<RedshiftClusterInfo>> ListClustersAsync(CancellationToken ct = default)
    {
        var r = await redshift.DescribeClustersAsync(new Amazon.Redshift.Model.DescribeClustersRequest(), ct);
        return r.Clusters.Select(c => new RedshiftClusterInfo(c.ClusterIdentifier, c.NodeType, c.ClusterStatus, c.DBName, c.Endpoint?.Address, c.Endpoint?.Port, c.NumberOfNodes, c.ClusterCreateTime)).ToList();
    }

    public async Task<RedshiftClusterInfo> DescribeClusterAsync(string clusterIdentifier, CancellationToken ct = default)
    {
        var r = await redshift.DescribeClustersAsync(new Amazon.Redshift.Model.DescribeClustersRequest
        {
            ClusterIdentifier = clusterIdentifier
        }, ct);
        var c = r.Clusters.First();
        return new RedshiftClusterInfo(c.ClusterIdentifier, c.NodeType, c.ClusterStatus, c.DBName, c.Endpoint?.Address, c.Endpoint?.Port, c.NumberOfNodes, c.ClusterCreateTime);
    }

    public async Task DeleteClusterAsync(string clusterIdentifier, bool skipFinalSnapshot = true, CancellationToken ct = default)
    {
        await redshift.DeleteClusterAsync(new Amazon.Redshift.Model.DeleteClusterRequest
        {
            ClusterIdentifier        = clusterIdentifier,
            SkipFinalClusterSnapshot = skipFinalSnapshot
        }, ct);
    }
}
