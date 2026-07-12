namespace LocalStackApp.Models;

public record CreateScheduleRequest(
    string Name,
    string GroupName,
    string ScheduleExpression,
    string RoleArn,
    string TargetArn,
    string TargetInput,
    string? Description = null,
    string State = "ENABLED",
    string FlexibleTimeWindowMode = "OFF");

public record ScheduleInfo(string Name, string? GroupName, string? Arn, string? State, string? ScheduleExpression, string? Description);

public record CreateScheduleGroupRequest(string Name);
public record ScheduleGroupInfo(string Name, string? Arn, string? State, DateTime? CreationDate);
