namespace LocalStackApp.Models;

public record StartTranscriptionRequest(string JobName, string MediaUri, string MediaFormat = "mp3", string LanguageCode = "en-US", string OutputBucketName = "");
public record TranscriptionJobInfo(string JobName, string? JobStatus, string? LanguageCode, DateTime? CreationTime, DateTime? CompletionTime, string? TranscriptUri, string? FailureReason);
