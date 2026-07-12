using Amazon.EventBridge;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class EventBridgeService(
    IAmazonEventBridge eventBridgeClient,
    ILogger<EventBridgeService> logger) : IEventBridgeService
{
    public async Task<CreateEventBusResponse> CreateEventBusAsync(
        CreateEventBusRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating event bus: {EventBusName}", request.EventBusName);

        var response = await eventBridgeClient.CreateEventBusAsync(new Amazon.EventBridge.Model.CreateEventBusRequest
        {
            Name = request.EventBusName
        }, cancellationToken);

        return new CreateEventBusResponse(response.EventBusArn, request.EventBusName);
    }

    public async Task<ListEventBusesResponse> ListEventBusesAsync(CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Listing all event buses");

        var response = await eventBridgeClient.ListEventBusesAsync(new Amazon.EventBridge.Model.ListEventBusesRequest(), cancellationToken);
        var buses    = response.EventBuses.Select(b => new EventBusInfo(b.Name, b.Arn)).ToList();

        return new ListEventBusesResponse(buses, buses.Count);
    }

    public async Task<PutEventResponse> PutEventAsync(
        PutEventRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Putting event to bus: {EventBusName} source={Source} detailType={DetailType}",
            request.EventBusName, request.Source, request.DetailType);

        var entry = new Amazon.EventBridge.Model.PutEventsRequestEntry
        {
            EventBusName = request.EventBusName,
            Source       = request.Source,
            DetailType   = request.DetailType,
            Detail       = request.Detail,
            Time         = DateTime.TryParse(request.Time, out var t) ? t : DateTime.UtcNow
        };

        var response = await eventBridgeClient.PutEventsAsync(new Amazon.EventBridge.Model.PutEventsRequest
        {
            Entries = [entry]
        }, cancellationToken);

        var result  = response.Entries.FirstOrDefault();
        var success = result?.ErrorCode is null;

        return new PutEventResponse(result?.EventId, success, result?.ErrorMessage);
    }

    public async Task<PutRuleResponse> PutRuleAsync(
        PutRuleRequest request,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating rule: {RuleName} on bus: {EventBusName}", request.RuleName, request.EventBusName);

        var response = await eventBridgeClient.PutRuleAsync(new Amazon.EventBridge.Model.PutRuleRequest
        {
            Name         = request.RuleName,
            EventBusName = request.EventBusName,
            EventPattern = request.EventPattern,
            Description  = request.Description,
            State        = request.State == "ENABLED" ? Amazon.EventBridge.RuleState.ENABLED : Amazon.EventBridge.RuleState.DISABLED
        }, cancellationToken);

        return new PutRuleResponse(response.RuleArn, request.RuleName);
    }

    public async Task<List<EventRuleInfo>> ListRulesAsync(string eventBusName, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Listing rules for bus: {EventBusName}", eventBusName);

        var response = await eventBridgeClient.ListRulesAsync(new Amazon.EventBridge.Model.ListRulesRequest
        {
            EventBusName = eventBusName
        }, cancellationToken);

        return response.Rules
            .Select(r => new EventRuleInfo(r.Name, r.Arn, r.State?.Value, r.EventPattern, r.Description))
            .ToList();
    }

    public async Task DeleteRuleAsync(string ruleName, string eventBusName, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting rule: {RuleName} from bus: {EventBusName}", ruleName, eventBusName);

        await eventBridgeClient.DeleteRuleAsync(new Amazon.EventBridge.Model.DeleteRuleRequest
        {
            Name         = ruleName,
            EventBusName = eventBusName
        }, cancellationToken);
    }

    public async Task DeleteEventBusAsync(string eventBusName, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Deleting event bus: {EventBusName}", eventBusName);

        await eventBridgeClient.DeleteEventBusAsync(new Amazon.EventBridge.Model.DeleteEventBusRequest
        {
            Name = eventBusName
        }, cancellationToken);
    }
}
