using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IEc2Service
{
    Task<List<Ec2InstanceInfo>> DescribeInstancesAsync(CancellationToken ct = default);
    Task<List<Ec2KeyPairInfo>> ListKeyPairsAsync(CancellationToken ct = default);
    Task<Ec2NewKeyPairResponse> CreateKeyPairAsync(CreateKeyPairRequest request, CancellationToken ct = default);
    Task<List<Ec2VpcInfo>> ListVpcsAsync(CancellationToken ct = default);
    Task<List<Ec2SecurityGroupInfo>> ListSecurityGroupsAsync(string? vpcId = null, CancellationToken ct = default);
}
