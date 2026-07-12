namespace LocalStackApp.Models;

public record RequestAcmCertificateRequest(string DomainName, string ValidationMethod = "DNS", List<string>? SubjectAlternativeNames = null);
public record AcmCertificateInfo(string CertificateArn, string? DomainName, string? Status, DateTime? CreatedAt, DateTime? IssuedAt, DateTime? NotAfter);
