using LocalStackApp.Models;
namespace LocalStackApp.Services;
public interface ITranscribeService
{
    Task<TranscriptionJobInfo> StartTranscriptionJobAsync(StartTranscriptionRequest request, CancellationToken ct = default);
    Task<List<TranscriptionJobInfo>> ListTranscriptionJobsAsync(CancellationToken ct = default);
    Task<TranscriptionJobInfo> GetTranscriptionJobAsync(string jobName, CancellationToken ct = default);
    Task DeleteTranscriptionJobAsync(string jobName, CancellationToken ct = default);
}
