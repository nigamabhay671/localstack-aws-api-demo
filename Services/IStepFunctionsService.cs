using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IStepFunctionsService
{
    Task<StateMachineInfo> CreateStateMachineAsync(CreateStateMachineRequest request, CancellationToken ct = default);
    Task<List<StateMachineInfo>> ListStateMachinesAsync(CancellationToken ct = default);
    Task<StartExecutionResponse> StartExecutionAsync(StartExecutionRequest request, CancellationToken ct = default);
    Task<List<ExecutionInfo>> ListExecutionsAsync(string stateMachineArn, CancellationToken ct = default);
    Task<DescribeExecutionResponse> DescribeExecutionAsync(string executionArn, CancellationToken ct = default);
    Task DeleteStateMachineAsync(string stateMachineArn, CancellationToken ct = default);
}
