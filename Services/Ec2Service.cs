using Amazon.EC2;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class Ec2Service(IAmazonEC2 ec2, ILogger<Ec2Service> logger) : IEc2Service
{
    public async Task<List<Ec2InstanceInfo>> DescribeInstancesAsync(CancellationToken ct = default)
    {
        var r = await ec2.DescribeInstancesAsync(new Amazon.EC2.Model.DescribeInstancesRequest(), ct);
        return r.Reservations
            .SelectMany(res => res.Instances)
            .Select(i => new Ec2InstanceInfo(i.InstanceId, i.InstanceType?.Value, i.State?.Name?.Value, i.ImageId, i.PublicIpAddress, i.PrivateIpAddress, i.LaunchTime))
            .ToList();
    }

    public async Task<List<Ec2KeyPairInfo>> ListKeyPairsAsync(CancellationToken ct = default)
    {
        var r = await ec2.DescribeKeyPairsAsync(new Amazon.EC2.Model.DescribeKeyPairsRequest(), ct);
        return r.KeyPairs.Select(k => new Ec2KeyPairInfo(k.KeyName, k.KeyPairId, k.KeyFingerprint, k.CreateTime)).ToList();
    }

    public async Task<Ec2NewKeyPairResponse> CreateKeyPairAsync(CreateKeyPairRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating EC2 key pair: {Name}", request.KeyName);
        await ec2.CreateKeyPairAsync(new Amazon.EC2.Model.CreateKeyPairRequest { KeyName = request.KeyName }, ct);
        return new Ec2NewKeyPairResponse(request.KeyName, null, "");
    }

    public async Task<List<Ec2VpcInfo>> ListVpcsAsync(CancellationToken ct = default)
    {
        var r = await ec2.DescribeVpcsAsync(new Amazon.EC2.Model.DescribeVpcsRequest(), ct);
        return r.Vpcs.Select(v => new Ec2VpcInfo(v.VpcId, v.CidrBlock, v.State?.Value, v.IsDefault)).ToList();
    }

    public async Task<List<Ec2SecurityGroupInfo>> ListSecurityGroupsAsync(string? vpcId = null, CancellationToken ct = default)
    {
        var req = new Amazon.EC2.Model.DescribeSecurityGroupsRequest();
        if (vpcId is not null)
            req.Filters = [new Amazon.EC2.Model.Filter { Name = "vpc-id", Values = [vpcId] }];
        var r = await ec2.DescribeSecurityGroupsAsync(req, ct);
        return r.SecurityGroups.Select(sg => new Ec2SecurityGroupInfo(sg.GroupId, sg.GroupName, sg.Description, sg.VpcId)).ToList();
    }
}
