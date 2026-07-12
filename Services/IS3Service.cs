using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IS3Service
{
    Task<CreateBucketResponse> CreateBucketAsync(CreateBucketRequest request, CancellationToken ct = default);
    Task<List<BucketInfo>> ListBucketsAsync(CancellationToken ct = default);
    Task<PutS3ObjectResponse> PutObjectAsync(PutS3ObjectRequest request, CancellationToken ct = default);
    Task<GetS3ObjectResponse> GetObjectAsync(string bucketName, string key, CancellationToken ct = default);
    Task<ListS3ObjectsResponse> ListObjectsAsync(ListS3ObjectsRequest request, CancellationToken ct = default);
    Task DeleteObjectAsync(string bucketName, string key, CancellationToken ct = default);
    Task DeleteBucketAsync(string bucketName, CancellationToken ct = default);
}
