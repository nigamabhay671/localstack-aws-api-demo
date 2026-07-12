using Amazon.SecurityToken;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class StsService(IAmazonSecurityTokenService sts) : IStsService
{
    public async Task<CallerIdentityResponse> GetCallerIdentityAsync(CancellationToken ct = default)
    {
        var r = await sts.GetCallerIdentityAsync(new Amazon.SecurityToken.Model.GetCallerIdentityRequest(), ct);
        return new CallerIdentityResponse(r.UserId, r.Account, r.Arn);
    }

    public async Task<AssumeRoleResponse> AssumeRoleAsync(AssumeRoleRequest request, CancellationToken ct = default)
    {
        var r = await sts.AssumeRoleAsync(new Amazon.SecurityToken.Model.AssumeRoleRequest
        {
            RoleArn          = request.RoleArn,
            RoleSessionName  = request.RoleSessionName,
            DurationSeconds  = request.DurationSeconds
        }, ct);
        var c = r.Credentials;
        return new AssumeRoleResponse(
            new AssumedRoleCredentials(c.AccessKeyId, c.SecretAccessKey, c.SessionToken, c.Expiration),
            r.AssumedRoleUser.Arn);
    }
}
