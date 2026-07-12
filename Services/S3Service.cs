using Amazon.S3;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class S3Service(IAmazonS3 s3, ILogger<S3Service> logger) : IS3Service
{
    public async Task<CreateBucketResponse> CreateBucketAsync(CreateBucketRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating bucket: {Bucket}", request.BucketName);
        await s3.PutBucketAsync(new Amazon.S3.Model.PutBucketRequest
        {
            BucketName       = request.BucketName,
            UseClientRegion  = true
        }, ct);
        return new CreateBucketResponse(request.BucketName, $"/{request.BucketName}");
    }

    public async Task<List<BucketInfo>> ListBucketsAsync(CancellationToken ct = default)
    {
        var r = await s3.ListBucketsAsync(ct);
        return r.Buckets.Select(b => new BucketInfo(b.BucketName, b.CreationDate)).ToList();
    }

    public async Task<PutS3ObjectResponse> PutObjectAsync(PutS3ObjectRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("PutObject {Key} → {Bucket}", request.Key, request.BucketName);
        var r = await s3.PutObjectAsync(new Amazon.S3.Model.PutObjectRequest
        {
            BucketName  = request.BucketName,
            Key         = request.Key,
            ContentBody = request.Content,
            ContentType = request.ContentType
        }, ct);
        return new PutS3ObjectResponse(r.ETag ?? "", request.Key, request.BucketName);
    }

    public async Task<GetS3ObjectResponse> GetObjectAsync(string bucketName, string key, CancellationToken ct = default)
    {
        using var r      = await s3.GetObjectAsync(bucketName, key, ct);
        using var reader = new StreamReader(r.ResponseStream);
        var content      = await reader.ReadToEndAsync(ct);
        return new GetS3ObjectResponse(key, content, r.Headers.ContentType ?? "", r.ContentLength, r.LastModified);
    }

    public async Task<ListS3ObjectsResponse> ListObjectsAsync(ListS3ObjectsRequest request, CancellationToken ct = default)
    {
        var r = await s3.ListObjectsV2Async(new Amazon.S3.Model.ListObjectsV2Request
        {
            BucketName = request.BucketName,
            Prefix     = request.Prefix,
            MaxKeys    = request.MaxKeys
        }, ct);
        var objects = r.S3Objects.Select(o => new S3ObjectInfo(o.Key, o.Size, o.LastModified, o.ETag)).ToList();
        return new ListS3ObjectsResponse(request.BucketName, objects, objects.Count);
    }

    public async Task DeleteObjectAsync(string bucketName, string key, CancellationToken ct = default)
    {
        await s3.DeleteObjectAsync(bucketName, key, ct);
    }

    public async Task DeleteBucketAsync(string bucketName, CancellationToken ct = default)
    {
        logger.LogInformation("Deleting bucket: {Bucket}", bucketName);
        await s3.DeleteBucketAsync(bucketName, ct);
    }
}
