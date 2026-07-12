namespace LocalStackApp.Models;

public record CreateEventBusRequest(
    string EventBusName,
    string? Description = null);

public record CreateEventBusResponse(
    string EventBusArn,
    string EventBusName);

public record PutEventRequest(
    string EventBusName,
    string Source,
    string DetailType,
    string Detail,
    string? Time = null);

public record PutEventResponse(
    string? EventId,
    bool Success,
    string? ErrorMessage);

public record PutRuleRequest(
    string RuleName,
    string EventBusName,
    string EventPattern,
    string? Description = null,
    string State = "ENABLED");

public record PutRuleResponse(
    string RuleArn,
    string RuleName);

public record EventBusInfo(
    string Name,
    string Arn);

public record ListEventBusesResponse(
    List<EventBusInfo> EventBuses,
    int Count);

public record EventRuleInfo(
    string Name,
    string? Arn,
    string? State,
    string? EventPattern,
    string? Description);
