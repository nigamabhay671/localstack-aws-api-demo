namespace LocalStackApp.Models;

public record CreateQueueRequest(
    string QueueName,
    bool IsFifo = false,
    int VisibilityTimeoutSeconds = 30,
    int MessageRetentionPeriodSeconds = 86400);

public record CreateQueueResponse(
    string QueueUrl,
    string QueueName);

public record SendMessageRequest(
    string QueueUrl,
    string MessageBody,
    string? MessageGroupId = null,
    string? MessageDeduplicationId = null);

public record SendMessageResponse(
    string MessageId,
    string MD5OfMessageBody,
    string? SequenceNumber);

public record ReceiveMessagesRequest(
    string QueueUrl,
    int MaxMessages = 10,
    int WaitTimeSeconds = 0,
    int VisibilityTimeoutSeconds = 30);

public record SqsMessage(
    string MessageId,
    string Body,
    string ReceiptHandle,
    Dictionary<string, string>? Attributes);

public record ReceiveMessagesResponse(
    List<SqsMessage> Messages,
    int Count);

public record DeleteMessageRequest(
    string QueueUrl,
    string ReceiptHandle);

public record QueueInfo(
    string QueueUrl,
    string? QueueArn,
    int ApproximateNumberOfMessages,
    int ApproximateNumberOfMessagesNotVisible);
