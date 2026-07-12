using Amazon.CertificateManager;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class AcmService(IAmazonCertificateManager acm, ILogger<AcmService> logger) : IAcmService
{
    public async Task<AcmCertificateInfo> RequestCertificateAsync(RequestAcmCertificateRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Requesting ACM certificate for: {Domain}", request.DomainName);
        var req = new Amazon.CertificateManager.Model.RequestCertificateRequest
        {
            DomainName        = request.DomainName,
            ValidationMethod  = Amazon.CertificateManager.ValidationMethod.FindValue(request.ValidationMethod)
        };
        if (request.SubjectAlternativeNames?.Count > 0)
            req.SubjectAlternativeNames = request.SubjectAlternativeNames;
        var r = await acm.RequestCertificateAsync(req, ct);
        return new AcmCertificateInfo(r.CertificateArn, request.DomainName, "PENDING_VALIDATION", DateTime.UtcNow, null, null);
    }

    public async Task<List<AcmCertificateInfo>> ListCertificatesAsync(CancellationToken ct = default)
    {
        var r = await acm.ListCertificatesAsync(new Amazon.CertificateManager.Model.ListCertificatesRequest(), ct);
        return r.CertificateSummaryList.Select(c => new AcmCertificateInfo(c.CertificateArn, c.DomainName, c.Status?.Value, null, null, null)).ToList();
    }

    public async Task<AcmCertificateInfo> DescribeCertificateAsync(string certificateArn, CancellationToken ct = default)
    {
        var r = await acm.DescribeCertificateAsync(new Amazon.CertificateManager.Model.DescribeCertificateRequest
        {
            CertificateArn = certificateArn
        }, ct);
        var c = r.Certificate;
        return new AcmCertificateInfo(c.CertificateArn, c.DomainName, c.Status?.Value, c.CreatedAt, c.IssuedAt, c.NotAfter);
    }

    public async Task DeleteCertificateAsync(string certificateArn, CancellationToken ct = default)
    {
        await acm.DeleteCertificateAsync(new Amazon.CertificateManager.Model.DeleteCertificateRequest
        {
            CertificateArn = certificateArn
        }, ct);
    }
}
