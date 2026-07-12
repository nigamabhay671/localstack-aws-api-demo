using Amazon.SimpleSystemsManagement;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SsmService(IAmazonSimpleSystemsManagement ssm, ILogger<SsmService> logger) : ISsmService
{
    public async Task PutParameterAsync(PutSsmParameterRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("SSM PutParameter: {Name}", request.Name);
        await ssm.PutParameterAsync(new Amazon.SimpleSystemsManagement.Model.PutParameterRequest
        {
            Name        = request.Name,
            Value       = request.Value,
            Type        = Amazon.SimpleSystemsManagement.ParameterType.FindValue(request.Type),
            Description = request.Description,
            Overwrite   = request.Overwrite
        }, ct);
    }

    public async Task<SsmParameterInfo> GetParameterAsync(string name, bool decrypt = true, CancellationToken ct = default)
    {
        var r = await ssm.GetParameterAsync(new Amazon.SimpleSystemsManagement.Model.GetParameterRequest
        {
            Name            = name,
            WithDecryption  = decrypt
        }, ct);
        var p = r.Parameter;
        return new SsmParameterInfo(p.Name, p.Value, p.Type?.Value ?? "", p.ARN, p.LastModifiedDate, (int?)p.Version);
    }

    public async Task<List<SsmParameterInfo>> GetParametersByPathAsync(GetSsmParametersByPathRequest request, CancellationToken ct = default)
    {
        var r = await ssm.GetParametersByPathAsync(new Amazon.SimpleSystemsManagement.Model.GetParametersByPathRequest
        {
            Path            = request.Path,
            Recursive       = request.Recursive,
            WithDecryption  = request.Decrypt,
            MaxResults      = request.MaxResults
        }, ct);
        return r.Parameters.Select(p => new SsmParameterInfo(p.Name, p.Value, p.Type?.Value ?? "", p.ARN, p.LastModifiedDate, (int?)p.Version)).ToList();
    }

    public async Task<List<SsmParameterSummary>> ListParametersAsync(CancellationToken ct = default)
    {
        var r = await ssm.DescribeParametersAsync(new Amazon.SimpleSystemsManagement.Model.DescribeParametersRequest(), ct);
        return r.Parameters.Select(p => new SsmParameterSummary(p.Name, p.Type?.Value ?? "", p.LastModifiedDate)).ToList();
    }

    public async Task DeleteParameterAsync(string name, CancellationToken ct = default)
    {
        await ssm.DeleteParameterAsync(new Amazon.SimpleSystemsManagement.Model.DeleteParameterRequest { Name = name }, ct);
    }
}
