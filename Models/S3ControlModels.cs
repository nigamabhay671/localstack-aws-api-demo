namespace LocalStackApp.Models;

public record CreateS3AccessPointRequest(string Name, string BucketName, string AccountId);
public record S3AccessPointInfo(string Name, string? AccessPointArn, string? BucketName, string? Alias);
