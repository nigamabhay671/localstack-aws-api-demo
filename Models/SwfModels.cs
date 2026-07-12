namespace LocalStackApp.Models;

public record RegisterSwfDomainRequest(string Name, string WorkflowRetentionPeriodInDays = "30", string? Description = null);
public record SwfDomainInfo(string Name, string? Status, string? Description, string? Arn);
public record RegisterSwfActivityRequest(string Domain, string Name, string Version, string? Description = null, string DefaultTaskStartToCloseTimeout = "300");
public record SwfActivityTypeInfo(string Name, string Version, string? Status, string? Description);
