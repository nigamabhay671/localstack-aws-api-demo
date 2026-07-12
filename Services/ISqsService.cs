using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISqsService
{
    Task<CreateQueueResponse> CreateQueueAsync(CreateQueueRequest request, CancellationToken cancellationToken = default);
    Task<List<QueueInfo>> ListQueuesAsync(CancellationToken cancellationToken = default);
    Task<QueueInfo> GetQueueInfoAsync(string queueUrl, CancellationToken cancellationToken = default);
    Task<SendMessageResponse> SendMessageAsync(SendMessageRequest request, CancellationToken cancellationToken = default);
    Task<ReceiveMessagesResponse> ReceiveMessagesAsync(ReceiveMessagesRequest request, CancellationToken cancellationToken = default);
    Task DeleteMessageAsync(DeleteMessageRequest request, CancellationToken cancellationToken = default);
    Task DeleteQueueAsync(string queueUrl, CancellationToken cancellationToken = default);
}
