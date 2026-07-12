using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISesService
{
    Task VerifyEmailIdentityAsync(SesVerifyEmailRequest request, CancellationToken ct = default);
    Task<List<SesEmailIdentityInfo>> ListIdentitiesAsync(CancellationToken ct = default);
    Task<SesSendEmailResponse> SendEmailAsync(SesSendEmailRequest request, CancellationToken ct = default);
    Task<SesSendQuota> GetSendQuotaAsync(CancellationToken ct = default);
    Task DeleteIdentityAsync(string identity, CancellationToken ct = default);
}
