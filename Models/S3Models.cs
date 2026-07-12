namespace LocalStackApp.Models;

public record CreateBucketRequest(string BucketName);
public record CreateBucketResponse(string BucketName, string Location);
public record BucketInfo(string BucketName, DateTime? CreationDate);
public record PutS3ObjectRequest(string BucketName, string Key, string Content, string ContentType = "text/plain");
public record PutS3ObjectResponse(string ETag, string Key, string BucketName);
public record GetS3ObjectResponse(string Key, string Content, string ContentType, long ContentLength, DateTime? LastModified);
public record S3ObjectInfo(string Key, long Size, DateTime? LastModified, string? ETag);
public record ListS3ObjectsRequest(string BucketName, string? Prefix = null, int MaxKeys = 100);
public record ListS3ObjectsResponse(string BucketName, List<S3ObjectInfo> Objects, int Count);
