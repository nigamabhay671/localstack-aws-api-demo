using Amazon.Kinesis;
using Amazon.KinesisFirehose;
using LocalStackApp.Models;
using System.Text;

namespace LocalStackApp.Services;

public class KinesisService(IAmazonKinesis kinesis, ILogger<KinesisService> logger) : IKinesisService
{
    public async Task<KinesisStreamInfo> CreateStreamAsync(CreateKinesisStreamRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating Kinesis stream: {Name}", request.StreamName);
        await kinesis.CreateStreamAsync(new Amazon.Kinesis.Model.CreateStreamRequest
        {
            StreamName = request.StreamName,
            ShardCount = request.ShardCount
        }, ct);
        return new KinesisStreamInfo(request.StreamName, null, "CREATING", request.ShardCount);
    }

    public async Task<List<KinesisStreamInfo>> ListStreamsAsync(CancellationToken ct = default)
    {
        var r = await kinesis.ListStreamsAsync(new Amazon.Kinesis.Model.ListStreamsRequest(), ct);
        return r.StreamNames.Select(n => new KinesisStreamInfo(n, null, null, null)).ToList();
    }

    public async Task<PutKinesisRecordResponse> PutRecordAsync(PutKinesisRecordRequest request, CancellationToken ct = default)
    {
        var data = new MemoryStream(Encoding.UTF8.GetBytes(request.Data));
        var r = await kinesis.PutRecordAsync(new Amazon.Kinesis.Model.PutRecordRequest
        {
            StreamName    = request.StreamName,
            Data          = data,
            PartitionKey  = request.PartitionKey
        }, ct);
        return new PutKinesisRecordResponse(r.ShardId, r.SequenceNumber);
    }

    public async Task<GetKinesisRecordsResponse> GetRecordsAsync(GetKinesisRecordsRequest request, CancellationToken ct = default)
    {
        // Get shard iterator first
        var iterResp = await kinesis.GetShardIteratorAsync(new Amazon.Kinesis.Model.GetShardIteratorRequest
        {
            StreamName         = request.StreamName,
            ShardId            = request.ShardId,
            ShardIteratorType  = Amazon.Kinesis.ShardIteratorType.FindValue(request.ShardIteratorType)
        }, ct);

        var r = await kinesis.GetRecordsAsync(new Amazon.Kinesis.Model.GetRecordsRequest
        {
            ShardIterator = iterResp.ShardIterator,
            Limit         = request.Limit
        }, ct);

        var records = r.Records.Select(rec => new KinesisRecord(
            rec.SequenceNumber,
            rec.ApproximateArrivalTimestamp,
            Encoding.UTF8.GetString(rec.Data.ToArray()),
            rec.PartitionKey)).ToList();
        return new GetKinesisRecordsResponse(records, records.Count);
    }

    public async Task DeleteStreamAsync(string streamName, CancellationToken ct = default)
    {
        await kinesis.DeleteStreamAsync(new Amazon.Kinesis.Model.DeleteStreamRequest { StreamName = streamName }, ct);
    }
}

public class FirehoseService(IAmazonKinesisFirehose firehose, ILogger<FirehoseService> logger) : IFirehoseService
{
    public async Task<FirehoseStreamInfo> CreateDeliveryStreamAsync(CreateFirehoseStreamRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating Firehose delivery stream: {Name}", request.DeliveryStreamName);
        var r = await firehose.CreateDeliveryStreamAsync(new Amazon.KinesisFirehose.Model.CreateDeliveryStreamRequest
        {
            DeliveryStreamName = request.DeliveryStreamName,
            S3DestinationConfiguration = new Amazon.KinesisFirehose.Model.S3DestinationConfiguration
            {
                BucketARN = request.S3BucketArn,
                RoleARN   = request.RoleArn,
                Prefix    = request.Prefix
            }
        }, ct);
        return new FirehoseStreamInfo(request.DeliveryStreamName, r.DeliveryStreamARN, "CREATING");
    }

    public async Task<List<FirehoseStreamInfo>> ListDeliveryStreamsAsync(CancellationToken ct = default)
    {
        var r = await firehose.ListDeliveryStreamsAsync(new Amazon.KinesisFirehose.Model.ListDeliveryStreamsRequest(), ct);
        return r.DeliveryStreamNames.Select(n => new FirehoseStreamInfo(n, null, null)).ToList();
    }

    public async Task<PutFirehoseRecordResponse> PutRecordAsync(PutFirehoseRecordRequest request, CancellationToken ct = default)
    {
        var data = new MemoryStream(Encoding.UTF8.GetBytes(request.Data));
        var r = await firehose.PutRecordAsync(new Amazon.KinesisFirehose.Model.PutRecordRequest
        {
            DeliveryStreamName = request.DeliveryStreamName,
            Record             = new Amazon.KinesisFirehose.Model.Record { Data = data }
        }, ct);
        return new PutFirehoseRecordResponse(r.RecordId);
    }

    public async Task DeleteDeliveryStreamAsync(string streamName, CancellationToken ct = default)
    {
        await firehose.DeleteDeliveryStreamAsync(new Amazon.KinesisFirehose.Model.DeleteDeliveryStreamRequest
        {
            DeliveryStreamName = streamName
        }, ct);
    }
}
