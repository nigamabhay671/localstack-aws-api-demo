namespace LocalStackApp.Models;

public record CreateSnsTopicRequest(string TopicName, bool IsFifo = false);
public record SnsTopicInfo(string TopicArn);
public record SnsPublishRequest(string TopicArn, string Message, string? Subject = null, string? MessageGroupId = null);
public record SnsPublishResponse(string MessageId);
public record SnsSubscribeRequest(string TopicArn, string Protocol, string Endpoint);
public record SnsSubscriptionInfo(string SubscriptionArn, string TopicArn, string Protocol, string Endpoint);
public record SnsSubscribeResponse(string SubscriptionArn);
