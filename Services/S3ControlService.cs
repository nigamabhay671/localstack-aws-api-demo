using Amazon.S3Control;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class S3ControlService(IAmazonS3Control s3control, ILogger<S3ControlService> logger) : IS3ControlService
{
    public async Task<S3AccessPointInfo> CreateAccessPointAsync(CreateS3AccessPointRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating S3 access point: {Name}", request.Name);
        var r = await s3control.CreateAccessPointAsync(new Amazon.S3Control.Model.CreateAccessPointRequest
        {
            AccountId = request.AccountId,
            Name      = request.Name,
            Bucket    = request.BucketName
        }, ct);
        return new S3AccessPointInfo(request.Name, r.AccessPointArn, request.BucketName, r.Alias);
    }

    public async Task<List<S3AccessPointInfo>> ListAccessPointsAsync(string accountId, string? bucket = null, CancellationToken ct = default)
    {
        var req = new Amazon.S3Control.Model.ListAccessPointsRequest { AccountId = accountId };
        if (bucket is not null) req.Bucket = bucket;
        var r = await s3control.ListAccessPointsAsync(req, ct);
        return r.AccessPointList.Select(ap => new S3AccessPointInfo(ap.Name, ap.AccessPointArn, ap.Bucket, ap.Alias)).ToList();
    }

    public async Task DeleteAccessPointAsync(string accountId, string name, CancellationToken ct = default)
    {
        await s3control.DeleteAccessPointAsync(new Amazon.S3Control.Model.DeleteAccessPointRequest
        {
            AccountId = accountId,
            Name      = name
        }, ct);
    }
}
