using Amazon.SimpleWorkflow;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SwfService(IAmazonSimpleWorkflow swf, ILogger<SwfService> logger) : ISwfService
{
    public async Task<SwfDomainInfo> RegisterDomainAsync(RegisterSwfDomainRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Registering SWF domain: {Name}", request.Name);
        await swf.RegisterDomainAsync(new Amazon.SimpleWorkflow.Model.RegisterDomainRequest
        {
            Name                                = request.Name,
            WorkflowExecutionRetentionPeriodInDays = request.WorkflowRetentionPeriodInDays,
            Description                         = request.Description
        }, ct);
        return new SwfDomainInfo(request.Name, "REGISTERED", request.Description, null);
    }

    public async Task<List<SwfDomainInfo>> ListDomainsAsync(CancellationToken ct = default)
    {
        var r = await swf.ListDomainsAsync(new Amazon.SimpleWorkflow.Model.ListDomainsRequest
        {
            RegistrationStatus = Amazon.SimpleWorkflow.RegistrationStatus.REGISTERED
        }, ct);
        return r.DomainInfos.Infos.Select(d => new SwfDomainInfo(d.Name, d.Status?.Value, d.Description, d.Arn)).ToList();
    }

    public async Task<SwfActivityTypeInfo> RegisterActivityTypeAsync(RegisterSwfActivityRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Registering SWF activity: {Name} v{Version}", request.Name, request.Version);
        await swf.RegisterActivityTypeAsync(new Amazon.SimpleWorkflow.Model.RegisterActivityTypeRequest
        {
            Domain                         = request.Domain,
            Name                           = request.Name,
            Version                        = request.Version,
            Description                    = request.Description,
            DefaultTaskStartToCloseTimeout = request.DefaultTaskStartToCloseTimeout
        }, ct);
        return new SwfActivityTypeInfo(request.Name, request.Version, "REGISTERED", request.Description);
    }

    public async Task<List<SwfActivityTypeInfo>> ListActivityTypesAsync(string domain, CancellationToken ct = default)
    {
        var r = await swf.ListActivityTypesAsync(new Amazon.SimpleWorkflow.Model.ListActivityTypesRequest
        {
            Domain             = domain,
            RegistrationStatus = Amazon.SimpleWorkflow.RegistrationStatus.REGISTERED
        }, ct);
        return r.ActivityTypeInfos.TypeInfos.Select(a => new SwfActivityTypeInfo(a.ActivityType.Name, a.ActivityType.Version, a.Status?.Value, a.Description)).ToList();
    }
}
