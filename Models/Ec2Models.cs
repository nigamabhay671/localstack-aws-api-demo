namespace LocalStackApp.Models;

public record Ec2InstanceInfo(string InstanceId, string? InstanceType, string? State, string? ImageId, string? PublicIpAddress, string? PrivateIpAddress, DateTime? LaunchTime);
public record Ec2KeyPairInfo(string KeyName, string? KeyPairId, string? KeyFingerprint, DateTime? CreateTime);
public record CreateKeyPairRequest(string KeyName);
public record Ec2NewKeyPairResponse(string KeyName, string? KeyPairId, string KeyMaterial);
public record Ec2VpcInfo(string VpcId, string? CidrBlock, string? State, bool IsDefault);
public record Ec2SecurityGroupInfo(string GroupId, string GroupName, string? Description, string? VpcId);
