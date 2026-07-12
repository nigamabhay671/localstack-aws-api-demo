using Amazon.AWSSupport;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SupportService(IAmazonAWSSupport support, ILogger<SupportService> logger) : ISupportService
{
    public async Task<List<SupportServiceInfo>> ListServicesAsync(string? language = "en", CancellationToken ct = default)
    {
        var r = await support.DescribeServicesAsync(new Amazon.AWSSupport.Model.DescribeServicesRequest
        {
            Language = language
        }, ct);
        return r.Services.Select(s => new SupportServiceInfo(s.Code, s.Name, s.Categories.Select(c => c.Name).ToList())).ToList();
    }

    public async Task<List<SupportCaseInfo>> ListCasesAsync(CancellationToken ct = default)
    {
        var r = await support.DescribeCasesAsync(new Amazon.AWSSupport.Model.DescribeCasesRequest(), ct);
        return r.Cases.Select(c => new SupportCaseInfo(c.CaseId, c.DisplayId, c.Subject, c.Status, c.ServiceCode, c.CategoryCode, c.SeverityCode, string.IsNullOrEmpty(c.TimeCreated) ? null : DateTime.Parse(c.TimeCreated))).ToList();
    }

    public async Task<CreateSupportCaseResponse> CreateCaseAsync(CreateSupportCaseRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating support case: {Subject}", request.Subject);
        var r = await support.CreateCaseAsync(new Amazon.AWSSupport.Model.CreateCaseRequest
        {
            Subject              = request.Subject,
            ServiceCode          = request.ServiceCode,
            CategoryCode         = request.CategoryCode,
            SeverityCode         = request.SeverityCode,
            CommunicationBody    = request.CommunicationBody,
            Language             = request.Language
        }, ct);
        return new CreateSupportCaseResponse(r.CaseId);
    }
}
