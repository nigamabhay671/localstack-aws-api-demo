namespace LocalStackApp.Models;

// ── Kinesis Data Streams ───────────────────────────────────────────────────────
public record CreateKinesisStreamRequest(string StreamName, int ShardCount = 1);
public record KinesisStreamInfo(string StreamName, string? StreamArn, string? StreamStatus, int? ShardCount);
public record PutKinesisRecordRequest(string StreamName, string Data, string PartitionKey);
public record PutKinesisRecordResponse(string ShardId, string SequenceNumber);
public record GetKinesisRecordsRequest(string StreamName, string ShardId, string ShardIteratorType = "TRIM_HORIZON", int Limit = 10);
public record KinesisRecord(string SequenceNumber, DateTime? ApproximateArrivalTimestamp, string Data, string PartitionKey);
public record GetKinesisRecordsResponse(List<KinesisRecord> Records, int Count);

// ── Kinesis Firehose ──────────────────────────────────────────────────────────
public record CreateFirehoseStreamRequest(string DeliveryStreamName, string S3BucketArn, string RoleArn, string? Prefix = null);
public record FirehoseStreamInfo(string DeliveryStreamName, string? DeliveryStreamArn, string? DeliveryStreamStatus);
public record PutFirehoseRecordRequest(string DeliveryStreamName, string Data);
public record PutFirehoseRecordResponse(string RecordId);
