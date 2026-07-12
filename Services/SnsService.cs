using Amazon.SimpleNotificationService;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SnsService(IAmazonSimpleNotificationService sns, ILogger<SnsService> logger) : ISnsService
{
    public async Task<SnsTopicInfo> CreateTopicAsync(CreateSnsTopicRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating SNS topic: {Name}", request.TopicName);
        var name = request.IsFifo && !request.TopicName.EndsWith(".fifo")
            ? $"{request.TopicName}.fifo" : request.TopicName;
        var attrs = request.IsFifo
            ? new Dictionary<string, string> { ["FifoTopic"] = "true", ["ContentBasedDeduplication"] = "true" }
            : null;
        var r = await sns.CreateTopicAsync(new Amazon.SimpleNotificationService.Model.CreateTopicRequest
        {
            Name       = name,
            Attributes = attrs
        }, ct);
        return new SnsTopicInfo(r.TopicArn);
    }

    public async Task<List<SnsTopicInfo>> ListTopicsAsync(CancellationToken ct = default)
    {
        var r = await sns.ListTopicsAsync(ct);
        return r.Topics.Select(t => new SnsTopicInfo(t.TopicArn)).ToList();
    }

    public async Task<SnsPublishResponse> PublishAsync(SnsPublishRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("SNS publish to {TopicArn}", request.TopicArn);
        var req = new Amazon.SimpleNotificationService.Model.PublishRequest
        {
            TopicArn = request.TopicArn,
            Message  = request.Message,
            Subject  = request.Subject
        };
        if (request.MessageGroupId is not null)
            req.MessageGroupId = request.MessageGroupId;
        var r = await sns.PublishAsync(req, ct);
        return new SnsPublishResponse(r.MessageId);
    }

    public async Task<SnsSubscribeResponse> SubscribeAsync(SnsSubscribeRequest request, CancellationToken ct = default)
    {
        var r = await sns.SubscribeAsync(new Amazon.SimpleNotificationService.Model.SubscribeRequest
        {
            TopicArn = request.TopicArn,
            Protocol = request.Protocol,
            Endpoint = request.Endpoint
        }, ct);
        return new SnsSubscribeResponse(r.SubscriptionArn);
    }

    public async Task<List<SnsSubscriptionInfo>> ListSubscriptionsAsync(CancellationToken ct = default)
    {
        var r = await sns.ListSubscriptionsAsync(ct);
        return r.Subscriptions.Select(s => new SnsSubscriptionInfo(s.SubscriptionArn, s.TopicArn, s.Protocol, s.Endpoint)).ToList();
    }

    public async Task UnsubscribeAsync(string subscriptionArn, CancellationToken ct = default)
    {
        await sns.UnsubscribeAsync(subscriptionArn, ct);
    }

    public async Task DeleteTopicAsync(string topicArn, CancellationToken ct = default)
    {
        await sns.DeleteTopicAsync(topicArn, ct);
    }
}
