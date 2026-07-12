namespace LocalStackApp.Models;

public record PutSsmParameterRequest(
    string Name,
    string Value,
    string Type = "String",
    string? Description = null,
    bool Overwrite = false);

public record SsmParameterInfo(string Name, string Value, string Type, string? Arn, DateTime? LastModified, int? Version);
public record GetSsmParametersByPathRequest(string Path, bool Recursive = true, bool Decrypt = true, int MaxResults = 10);
public record SsmParameterSummary(string Name, string Type, DateTime? LastModified);
