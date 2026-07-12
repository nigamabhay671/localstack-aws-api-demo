namespace LocalStackApp.Models;

public record SupportCaseInfo(string CaseId, string? DisplayId, string? Subject, string? Status, string? ServiceCode, string? CategoryCode, string? SeverityCode, DateTime? TimeCreated);
public record SupportServiceInfo(string Code, string Name, List<string> Categories);
public record CreateSupportCaseRequest(string Subject, string ServiceCode, string CategoryCode, string SeverityCode, string CommunicationBody, string? Language = "en");
public record CreateSupportCaseResponse(string CaseId);
