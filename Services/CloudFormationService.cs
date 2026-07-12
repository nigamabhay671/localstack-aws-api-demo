using Amazon.CloudFormation;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class CloudFormationService(IAmazonCloudFormation cfn, ILogger<CloudFormationService> logger) : ICloudFormationService
{
    public async Task<CfStackInfo> CreateStackAsync(CreateCfStackRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating CloudFormation stack: {Stack}", request.StackName);
        var req = new Amazon.CloudFormation.Model.CreateStackRequest
        {
            StackName    = request.StackName,
            TemplateBody = request.TemplateBody,
            Capabilities = request.Capabilities?.Select(c => Amazon.CloudFormation.Capability.FindValue(c).Value).ToList() ?? []
        };
        if (request.Parameters is not null)
            req.Parameters = request.Parameters.Select(p => new Amazon.CloudFormation.Model.Parameter
            {
                ParameterKey   = p.Key,
                ParameterValue = p.Value
            }).ToList();
        var r = await cfn.CreateStackAsync(req, ct);
        return new CfStackInfo(r.StackId, request.StackName, "CREATE_IN_PROGRESS", null, DateTime.UtcNow);
    }

    public async Task<List<CfStackInfo>> ListStacksAsync(CancellationToken ct = default)
    {
        var r = await cfn.ListStacksAsync(new Amazon.CloudFormation.Model.ListStacksRequest(), ct);
        return r.StackSummaries.Select(s => new CfStackInfo(s.StackId, s.StackName, s.StackStatus?.Value, s.TemplateDescription, s.CreationTime)).ToList();
    }

    public async Task<CfStackInfo> DescribeStackAsync(string stackName, CancellationToken ct = default)
    {
        var r = await cfn.DescribeStacksAsync(new Amazon.CloudFormation.Model.DescribeStacksRequest { StackName = stackName }, ct);
        var s = r.Stacks.First();
        return new CfStackInfo(s.StackId, s.StackName, s.StackStatus?.Value, s.Description, s.CreationTime);
    }

    public async Task<List<CfStackResource>> ListStackResourcesAsync(string stackName, CancellationToken ct = default)
    {
        var r = await cfn.ListStackResourcesAsync(new Amazon.CloudFormation.Model.ListStackResourcesRequest { StackName = stackName }, ct);
        return r.StackResourceSummaries.Select(res => new CfStackResource(res.LogicalResourceId, res.PhysicalResourceId, res.ResourceType, res.ResourceStatus?.Value)).ToList();
    }

    public async Task<List<CfStackOutput>> GetStackOutputsAsync(string stackName, CancellationToken ct = default)
    {
        var r = await cfn.DescribeStacksAsync(new Amazon.CloudFormation.Model.DescribeStacksRequest { StackName = stackName }, ct);
        var s = r.Stacks.First();
        return s.Outputs.Select(o => new CfStackOutput(o.OutputKey, o.OutputValue, o.Description)).ToList();
    }

    public async Task DeleteStackAsync(string stackName, CancellationToken ct = default)
    {
        await cfn.DeleteStackAsync(new Amazon.CloudFormation.Model.DeleteStackRequest { StackName = stackName }, ct);
    }
}
