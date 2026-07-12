using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ICloudWatchService
{
    Task PutMetricAsync(PutMetricRequest request, CancellationToken ct = default);
    Task<GetMetricStatsResponse> GetMetricStatisticsAsync(GetMetricStatsRequest request, CancellationToken ct = default);
    Task<AlarmInfo> CreateAlarmAsync(CreateAlarmRequest request, CancellationToken ct = default);
    Task<List<AlarmInfo>> ListAlarmsAsync(string? alarmNamePrefix = null, CancellationToken ct = default);
    Task DeleteAlarmAsync(string alarmName, CancellationToken ct = default);
}

public interface ICloudWatchLogsService
{
    Task CreateLogGroupAsync(CreateLogGroupRequest request, CancellationToken ct = default);
    Task<List<LogGroupInfo>> ListLogGroupsAsync(string? prefix = null, CancellationToken ct = default);
    Task CreateLogStreamAsync(CreateLogStreamRequest request, CancellationToken ct = default);
    Task PutLogEventsAsync(PutLogEventsRequest request, CancellationToken ct = default);
    Task<GetLogEventsResponse> GetLogEventsAsync(GetLogEventsRequest request, CancellationToken ct = default);
    Task DeleteLogGroupAsync(string logGroupName, CancellationToken ct = default);
}
