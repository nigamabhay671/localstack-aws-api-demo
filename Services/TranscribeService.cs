using Amazon.TranscribeService;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class TranscribeService(IAmazonTranscribeService transcribe, ILogger<TranscribeService> logger) : ITranscribeService
{
    public async Task<TranscriptionJobInfo> StartTranscriptionJobAsync(StartTranscriptionRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Starting transcription job: {Name}", request.JobName);
        var r = await transcribe.StartTranscriptionJobAsync(new Amazon.TranscribeService.Model.StartTranscriptionJobRequest
        {
            TranscriptionJobName = request.JobName,
            LanguageCode         = Amazon.TranscribeService.LanguageCode.FindValue(request.LanguageCode),
            MediaFormat          = Amazon.TranscribeService.MediaFormat.FindValue(request.MediaFormat),
            Media                = new Amazon.TranscribeService.Model.Media { MediaFileUri = request.MediaUri },
            OutputBucketName     = string.IsNullOrEmpty(request.OutputBucketName) ? null : request.OutputBucketName
        }, ct);
        var j = r.TranscriptionJob;
        return new TranscriptionJobInfo(j.TranscriptionJobName, j.TranscriptionJobStatus?.Value, j.LanguageCode?.Value, j.CreationTime, j.CompletionTime, j.Transcript?.TranscriptFileUri, j.FailureReason);
    }

    public async Task<List<TranscriptionJobInfo>> ListTranscriptionJobsAsync(CancellationToken ct = default)
    {
        var r = await transcribe.ListTranscriptionJobsAsync(new Amazon.TranscribeService.Model.ListTranscriptionJobsRequest(), ct);
        return r.TranscriptionJobSummaries.Select(j => new TranscriptionJobInfo(j.TranscriptionJobName, j.TranscriptionJobStatus?.Value, j.LanguageCode?.Value, j.CreationTime, j.CompletionTime, null, j.FailureReason)).ToList();
    }

    public async Task<TranscriptionJobInfo> GetTranscriptionJobAsync(string jobName, CancellationToken ct = default)
    {
        var r = await transcribe.GetTranscriptionJobAsync(new Amazon.TranscribeService.Model.GetTranscriptionJobRequest
        {
            TranscriptionJobName = jobName
        }, ct);
        var j = r.TranscriptionJob;
        return new TranscriptionJobInfo(j.TranscriptionJobName, j.TranscriptionJobStatus?.Value, j.LanguageCode?.Value, j.CreationTime, j.CompletionTime, j.Transcript?.TranscriptFileUri, j.FailureReason);
    }

    public async Task DeleteTranscriptionJobAsync(string jobName, CancellationToken ct = default)
    {
        await transcribe.DeleteTranscriptionJobAsync(new Amazon.TranscribeService.Model.DeleteTranscriptionJobRequest
        {
            TranscriptionJobName = jobName
        }, ct);
    }
}
