using Amazon.SQS;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SqsService(
    IAmazonSQS sqsClient,
    ILogger<SqsService> logger) : ISqsService
{
    public async Task<CreateQueueResponse> CreateQueueAsync(
        CreateQueueRequest request,
        CancellationToken cancellationToken = default)
    {
        var queueName = request.IsFifo && !request.QueueName.EndsWith(".fifo")
            ? $"{request.QueueName}.fifo"
            : request.QueueName;

        logger.LogInformation("Creating SQS queue: {QueueName}", queueName);

        var attributes = new Dictionary<string, string>
        {
            [QueueAttributeName.VisibilityTimeout]       = request.VisibilityTimeoutSeconds.ToString(),
            [QueueAttributeName.MessageRetentionPeriod]  = request.MessageRetentionPeriodSeconds.ToString()
        };

        if (request.IsFifo)
        {
            attributes[QueueAttributeName.FifoQueue]                 = "true";
            attributes[QueueAttributeName.ContentBasedDeduplication] = "true";
        }

        var response = await sqsClient.CreateQueueAsync(new Amazon.SQS.Model.CreateQueueRequest
        {
            QueueName  = queueName,
            Attributes = attributes
        }, cancellationToken);

        return new CreateQueueResponse(response.QueueUrl, queueName);
    }

    public async Task<List<QueueInfo>> ListQueuesAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Listing all SQS queues");

        var list   = await sqsClient.ListQueuesAsync(new Amazon.SQS.Model.ListQueuesRequest(), cancellationToken);
        var result = new List<QueueInfo>();

        foreach (var url in list.QueueUrls)
        {
            try   { result.Add(await GetQueueInfoAsync(url, cancellationToken)); }
            catch { result.Add(new QueueInfo(url, null, 0, 0)); }
        }

        return result;
    }

    public async Task<QueueInfo> GetQueueInfoAsync(string queueUrl, CancellationToken cancellationToken = default)
    {
        var attrs = await sqsClient.GetQueueAttributesAsync(new Amazon.SQS.Model.GetQueueAttributesRequest
        {
            QueueUrl       = queueUrl,
            AttributeNames = ["All"]
        }, cancellationToken);

        attrs.Attributes.TryGetValue(QueueAttributeName.QueueArn,                              out var arn);
        attrs.Attributes.TryGetValue(QueueAttributeName.ApproximateNumberOfMessages,           out var msgCount);
        attrs.Attributes.TryGetValue(QueueAttributeName.ApproximateNumberOfMessagesNotVisible, out var invisCount);

        return new QueueInfo(
            queueUrl,
            arn,
            int.TryParse(msgCount,    out var mc)  ? mc  : 0,
            int.TryParse(invisCount,  out var nvc) ? nvc : 0);
    }

    public async Task<SendMessageResponse> SendMessageAsync(
        SendMessageRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Sending message to: {QueueUrl}", request.QueueUrl);

        var sendRequest = new Amazon.SQS.Model.SendMessageRequest
        {
            QueueUrl    = request.QueueUrl,
            MessageBody = request.MessageBody
        };

        if (request.MessageGroupId is not null)
            sendRequest.MessageGroupId = request.MessageGroupId;

        if (request.MessageDeduplicationId is not null)
            sendRequest.MessageDeduplicationId = request.MessageDeduplicationId;

        var response = await sqsClient.SendMessageAsync(sendRequest, cancellationToken);

        return new SendMessageResponse(
            response.MessageId,
            response.MD5OfMessageBody,
            response.SequenceNumber);
    }

    public async Task<ReceiveMessagesResponse> ReceiveMessagesAsync(
        ReceiveMessagesRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Receiving messages from: {QueueUrl}", request.QueueUrl);

        var response = await sqsClient.ReceiveMessageAsync(new Amazon.SQS.Model.ReceiveMessageRequest
        {
            QueueUrl                    = request.QueueUrl,
            MaxNumberOfMessages         = Math.Clamp(request.MaxMessages, 1, 10),
            WaitTimeSeconds             = request.WaitTimeSeconds,
            VisibilityTimeout           = request.VisibilityTimeoutSeconds,
            MessageAttributeNames       = ["All"],
            MessageSystemAttributeNames = ["All"]
        }, cancellationToken);

        var messages = response.Messages
            .Select(m => new SqsMessage(m.MessageId, m.Body, m.ReceiptHandle, m.Attributes))
            .ToList();

        return new ReceiveMessagesResponse(messages, messages.Count);
    }

    public async Task DeleteMessageAsync(
        DeleteMessageRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting message from: {QueueUrl}", request.QueueUrl);

        await sqsClient.DeleteMessageAsync(request.QueueUrl, request.ReceiptHandle, cancellationToken);
    }

    public async Task DeleteQueueAsync(string queueUrl, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting queue: {QueueUrl}", queueUrl);
        await sqsClient.DeleteQueueAsync(queueUrl, cancellationToken);
    }
}
