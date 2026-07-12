namespace LocalStackApp.Models;

public record SesVerifyEmailRequest(string EmailAddress);
public record SesEmailIdentityInfo(string Identity, string? VerificationStatus);
public record SesSendEmailRequest(
    string From,
    List<string> ToAddresses,
    string Subject,
    string Body,
    bool IsHtml = false,
    List<string>? CcAddresses = null);
public record SesSendEmailResponse(string MessageId);
public record SesSendQuota(double Max24HourSend, double MaxSendRate, double SentLast24Hours);
