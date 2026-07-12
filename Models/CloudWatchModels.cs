namespace LocalStackApp.Models;

// ── CloudWatch Metrics ─────────────────────────────────────────────────────────
public record PutMetricRequest(
    string Namespace,
    string MetricName,
    double Value,
    string? Unit = "None",
    Dictionary<string, string>? Dimensions = null);

public record MetricDataPointInfo(DateTime Timestamp, double? Average, double? Sum, double? Minimum, double? Maximum, double? SampleCount, string? Unit);

public record GetMetricStatsRequest(
    string Namespace,
    string MetricName,
    DateTime StartTime,
    DateTime EndTime,
    int PeriodSeconds = 60,
    string Statistic = "Average",
    Dictionary<string, string>? Dimensions = null);

public record GetMetricStatsResponse(string Namespace, string MetricName, List<MetricDataPointInfo> DataPoints);

public record CreateAlarmRequest(
    string AlarmName,
    string Namespace,
    string MetricName,
    string ComparisonOperator,
    double Threshold,
    int EvaluationPeriods = 1,
    int PeriodSeconds = 60,
    string Statistic = "Average",
    string? AlarmDescription = null);

public record AlarmInfo(string AlarmName, string? AlarmArn, string? StateValue, string? AlarmDescription, double? Threshold);

// ── CloudWatch Logs ────────────────────────────────────────────────────────────
public record CreateLogGroupRequest(string LogGroupName, int? RetentionDays = null);
public record LogGroupInfo(string LogGroupName, DateTime? CreationTime, long? StoredBytes);
public record CreateLogStreamRequest(string LogGroupName, string LogStreamName);
public record PutLogEventsRequest(string LogGroupName, string LogStreamName, List<LogEventEntry> Events);
public record LogEventEntry(DateTime Timestamp, string Message);
public record GetLogEventsRequest(string LogGroupName, string LogStreamName, DateTime? StartTime = null, DateTime? EndTime = null, int Limit = 50);
public record LogEventInfo(DateTime Timestamp, string Message);
public record GetLogEventsResponse(List<LogEventInfo> Events, int Count);
