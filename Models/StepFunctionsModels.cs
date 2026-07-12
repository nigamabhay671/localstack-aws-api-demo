namespace LocalStackApp.Models;

public record CreateStateMachineRequest(string Name, string Definition, string RoleArn, string? Type = "STANDARD");
public record StateMachineInfo(string StateMachineArn, string Name, string? Type, string? Status, DateTime? CreationDate);
public record StartExecutionRequest(string StateMachineArn, string Input, string? Name = null);
public record StartExecutionResponse(string ExecutionArn, DateTime StartDate);
public record ExecutionInfo(string ExecutionArn, string? Name, string? Status, DateTime? StartDate, DateTime? StopDate);
public record DescribeExecutionResponse(string ExecutionArn, string? Status, string? Input, string? Output, DateTime? StartDate, DateTime? StopDate, string? Error, string? Cause);
