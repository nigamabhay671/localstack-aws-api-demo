using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IAcmService
{
    Task<AcmCertificateInfo> RequestCertificateAsync(RequestAcmCertificateRequest request, CancellationToken ct = default);
    Task<List<AcmCertificateInfo>> ListCertificatesAsync(CancellationToken ct = default);
    Task<AcmCertificateInfo> DescribeCertificateAsync(string certificateArn, CancellationToken ct = default);
    Task DeleteCertificateAsync(string certificateArn, CancellationToken ct = default);
}
