using Amazon.StepFunctions;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class StepFunctionsService(IAmazonStepFunctions sfn, ILogger<StepFunctionsService> logger) : IStepFunctionsService
{
    public async Task<StateMachineInfo> CreateStateMachineAsync(CreateStateMachineRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating state machine: {Name}", request.Name);
        var r = await sfn.CreateStateMachineAsync(new Amazon.StepFunctions.Model.CreateStateMachineRequest
        {
            Name       = request.Name,
            Definition = request.Definition,
            RoleArn    = request.RoleArn,
            Type       = Amazon.StepFunctions.StateMachineType.FindValue(request.Type ?? "STANDARD")
        }, ct);
        return new StateMachineInfo(r.StateMachineArn, request.Name, request.Type, "ACTIVE", r.CreationDate);
    }

    public async Task<List<StateMachineInfo>> ListStateMachinesAsync(CancellationToken ct = default)
    {
        var r = await sfn.ListStateMachinesAsync(new Amazon.StepFunctions.Model.ListStateMachinesRequest(), ct);
        return r.StateMachines.Select(m => new StateMachineInfo(m.StateMachineArn, m.Name, m.Type?.Value, "ACTIVE", m.CreationDate)).ToList();
    }

    public async Task<StartExecutionResponse> StartExecutionAsync(StartExecutionRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Starting execution on: {Arn}", request.StateMachineArn);
        var req = new Amazon.StepFunctions.Model.StartExecutionRequest
        {
            StateMachineArn = request.StateMachineArn,
            Input           = request.Input
        };
        if (request.Name is not null) req.Name = request.Name;
        var r = await sfn.StartExecutionAsync(req, ct);
        return new StartExecutionResponse(r.ExecutionArn, r.StartDate);
    }

    public async Task<List<ExecutionInfo>> ListExecutionsAsync(string stateMachineArn, CancellationToken ct = default)
    {
        var r = await sfn.ListExecutionsAsync(new Amazon.StepFunctions.Model.ListExecutionsRequest
        {
            StateMachineArn = stateMachineArn
        }, ct);
        return r.Executions.Select(e => new ExecutionInfo(e.ExecutionArn, e.Name, e.Status?.Value, e.StartDate, e.StopDate)).ToList();
    }

    public async Task<DescribeExecutionResponse> DescribeExecutionAsync(string executionArn, CancellationToken ct = default)
    {
        var r = await sfn.DescribeExecutionAsync(new Amazon.StepFunctions.Model.DescribeExecutionRequest
        {
            ExecutionArn = executionArn
        }, ct);
        return new DescribeExecutionResponse(r.ExecutionArn, r.Status?.Value, r.Input, r.Output, r.StartDate, r.StopDate, r.Error, r.Cause);
    }

    public async Task DeleteStateMachineAsync(string stateMachineArn, CancellationToken ct = default)
    {
        await sfn.DeleteStateMachineAsync(new Amazon.StepFunctions.Model.DeleteStateMachineRequest
        {
            StateMachineArn = stateMachineArn
        }, ct);
    }
}
