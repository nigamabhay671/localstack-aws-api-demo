using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IKinesisService
{
    Task<KinesisStreamInfo> CreateStreamAsync(CreateKinesisStreamRequest request, CancellationToken ct = default);
    Task<List<KinesisStreamInfo>> ListStreamsAsync(CancellationToken ct = default);
    Task<PutKinesisRecordResponse> PutRecordAsync(PutKinesisRecordRequest request, CancellationToken ct = default);
    Task<GetKinesisRecordsResponse> GetRecordsAsync(GetKinesisRecordsRequest request, CancellationToken ct = default);
    Task DeleteStreamAsync(string streamName, CancellationToken ct = default);
}

public interface IFirehoseService
{
    Task<FirehoseStreamInfo> CreateDeliveryStreamAsync(CreateFirehoseStreamRequest request, CancellationToken ct = default);
    Task<List<FirehoseStreamInfo>> ListDeliveryStreamsAsync(CancellationToken ct = default);
    Task<PutFirehoseRecordResponse> PutRecordAsync(PutFirehoseRecordRequest request, CancellationToken ct = default);
    Task DeleteDeliveryStreamAsync(string streamName, CancellationToken ct = default);
}
