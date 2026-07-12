using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISnsService
{
    Task<SnsTopicInfo> CreateTopicAsync(CreateSnsTopicRequest request, CancellationToken ct = default);
    Task<List<SnsTopicInfo>> ListTopicsAsync(CancellationToken ct = default);
    Task<SnsPublishResponse> PublishAsync(SnsPublishRequest request, CancellationToken ct = default);
    Task<SnsSubscribeResponse> SubscribeAsync(SnsSubscribeRequest request, CancellationToken ct = default);
    Task<List<SnsSubscriptionInfo>> ListSubscriptionsAsync(CancellationToken ct = default);
    Task UnsubscribeAsync(string subscriptionArn, CancellationToken ct = default);
    Task DeleteTopicAsync(string topicArn, CancellationToken ct = default);
}
