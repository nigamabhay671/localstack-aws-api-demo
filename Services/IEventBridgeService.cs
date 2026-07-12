using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IEventBridgeService
{
    Task<CreateEventBusResponse> CreateEventBusAsync(CreateEventBusRequest request, CancellationToken cancellationToken = default);
    Task<ListEventBusesResponse> ListEventBusesAsync(CancellationToken cancellationToken = default);
    Task<PutEventResponse> PutEventAsync(PutEventRequest request, CancellationToken cancellationToken = default);
    Task<PutRuleResponse> PutRuleAsync(PutRuleRequest request, CancellationToken cancellationToken = default);
    Task<List<EventRuleInfo>> ListRulesAsync(string eventBusName, CancellationToken cancellationToken = default);
    Task DeleteRuleAsync(string ruleName, string eventBusName, CancellationToken cancellationToken = default);
    Task DeleteEventBusAsync(string eventBusName, CancellationToken cancellationToken = default);
}
