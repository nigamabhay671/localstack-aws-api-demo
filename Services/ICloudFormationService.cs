using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ICloudFormationService
{
    Task<CfStackInfo> CreateStackAsync(CreateCfStackRequest request, CancellationToken ct = default);
    Task<List<CfStackInfo>> ListStacksAsync(CancellationToken ct = default);
    Task<CfStackInfo> DescribeStackAsync(string stackName, CancellationToken ct = default);
    Task<List<CfStackResource>> ListStackResourcesAsync(string stackName, CancellationToken ct = default);
    Task<List<CfStackOutput>> GetStackOutputsAsync(string stackName, CancellationToken ct = default);
    Task DeleteStackAsync(string stackName, CancellationToken ct = default);
}
