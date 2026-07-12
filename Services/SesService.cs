using Amazon.SimpleEmail;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SesService(IAmazonSimpleEmailService ses, ILogger<SesService> logger) : ISesService
{
    public async Task VerifyEmailIdentityAsync(SesVerifyEmailRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("SES verify: {Email}", request.EmailAddress);
        await ses.VerifyEmailIdentityAsync(new Amazon.SimpleEmail.Model.VerifyEmailIdentityRequest
        {
            EmailAddress = request.EmailAddress
        }, ct);
    }

    public async Task<List<SesEmailIdentityInfo>> ListIdentitiesAsync(CancellationToken ct = default)
    {
        var r    = await ses.ListIdentitiesAsync(new Amazon.SimpleEmail.Model.ListIdentitiesRequest(), ct);
        var veri = await ses.GetIdentityVerificationAttributesAsync(new Amazon.SimpleEmail.Model.GetIdentityVerificationAttributesRequest
        {
            Identities = r.Identities
        }, ct);
        return r.Identities.Select(id =>
        {
            veri.VerificationAttributes.TryGetValue(id, out var attrs);
            return new SesEmailIdentityInfo(id, attrs?.VerificationStatus?.Value);
        }).ToList();
    }

    public async Task<SesSendEmailResponse> SendEmailAsync(SesSendEmailRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("SES send email from {From} to {To}", request.From, string.Join(",", request.ToAddresses));
        var body = request.IsHtml
            ? new Amazon.SimpleEmail.Model.Body { Html = new Amazon.SimpleEmail.Model.Content { Data = request.Body } }
            : new Amazon.SimpleEmail.Model.Body { Text = new Amazon.SimpleEmail.Model.Content { Data = request.Body } };

        var r = await ses.SendEmailAsync(new Amazon.SimpleEmail.Model.SendEmailRequest
        {
            Source      = request.From,
            Destination = new Amazon.SimpleEmail.Model.Destination
            {
                ToAddresses = request.ToAddresses,
                CcAddresses = request.CcAddresses ?? []
            },
            Message = new Amazon.SimpleEmail.Model.Message
            {
                Subject = new Amazon.SimpleEmail.Model.Content { Data = request.Subject },
                Body    = body
            }
        }, ct);
        return new SesSendEmailResponse(r.MessageId);
    }

    public async Task<SesSendQuota> GetSendQuotaAsync(CancellationToken ct = default)
    {
        var r = await ses.GetSendQuotaAsync(ct);
        return new SesSendQuota(r.Max24HourSend, r.MaxSendRate, r.SentLast24Hours);
    }

    public async Task DeleteIdentityAsync(string identity, CancellationToken ct = default)
    {
        await ses.DeleteIdentityAsync(new Amazon.SimpleEmail.Model.DeleteIdentityRequest { Identity = identity }, ct);
    }
}
