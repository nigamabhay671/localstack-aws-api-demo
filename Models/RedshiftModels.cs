namespace LocalStackApp.Models;

public record CreateRedshiftClusterRequest(
    string ClusterIdentifier,
    string NodeType = "dc2.large",
    string MasterUsername = "admin",
    string MasterUserPassword = "Admin1234!",
    int NumberOfNodes = 1,
    string DBName = "dev",
    string ClusterType = "single-node");

public record RedshiftClusterInfo(
    string ClusterIdentifier,
    string? NodeType,
    string? ClusterStatus,
    string? DBName,
    string? Endpoint,
    int? Port,
    int? NumberOfNodes,
    DateTime? ClusterCreateTime);
