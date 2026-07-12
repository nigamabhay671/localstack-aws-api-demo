using Amazon.CloudWatch;
using Amazon.CloudWatch.Model;
using Amazon.CloudWatchLogs;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class CloudWatchService(IAmazonCloudWatch cw, ILogger<CloudWatchService> logger) : ICloudWatchService
{
    public async Task PutMetricAsync(PutMetricRequest request, CancellationToken ct = default)
    {
        var datum = new MetricDatum
        {
            MetricName = request.MetricName,
            Value      = request.Value,
            Unit       = Amazon.CloudWatch.StandardUnit.FindValue(request.Unit ?? "None"),
            Timestamp  = DateTime.UtcNow
        };
        if (request.Dimensions is not null)
            datum.Dimensions = request.Dimensions.Select(d => new Dimension { Name = d.Key, Value = d.Value }).ToList();

        await cw.PutMetricDataAsync(new PutMetricDataRequest
        {
            Namespace  = request.Namespace,
            MetricData = [datum]
        }, ct);
    }

    public async Task<GetMetricStatsResponse> GetMetricStatisticsAsync(GetMetricStatsRequest request, CancellationToken ct = default)
    {
        var req = new GetMetricStatisticsRequest
        {
            Namespace  = request.Namespace,
            MetricName = request.MetricName,
            StartTime  = request.StartTime,
            EndTime    = request.EndTime,
            Period     = request.PeriodSeconds,
            Statistics = [Statistic.FindValue(request.Statistic)]
        };
        if (request.Dimensions is not null)
            req.Dimensions = request.Dimensions.Select(d => new Dimension { Name = d.Key, Value = d.Value }).ToList();

        var r = await cw.GetMetricStatisticsAsync(req, ct);
        var points = r.Datapoints.Select(d => new MetricDataPointInfo(d.Timestamp, d.Average, d.Sum, d.Minimum, d.Maximum, d.SampleCount, d.Unit?.Value)).ToList();
        return new GetMetricStatsResponse(request.Namespace, request.MetricName, points);
    }

    public async Task<AlarmInfo> CreateAlarmAsync(CreateAlarmRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating CloudWatch alarm: {Name}", request.AlarmName);
        await cw.PutMetricAlarmAsync(new PutMetricAlarmRequest
        {
            AlarmName          = request.AlarmName,
            Namespace          = request.Namespace,
            MetricName         = request.MetricName,
            ComparisonOperator = ComparisonOperator.FindValue(request.ComparisonOperator),
            Threshold          = request.Threshold,
            EvaluationPeriods  = request.EvaluationPeriods,
            Period             = request.PeriodSeconds,
            Statistic          = Statistic.FindValue(request.Statistic),
            AlarmDescription   = request.AlarmDescription,
            ActionsEnabled     = false
        }, ct);
        return new AlarmInfo(request.AlarmName, null, "INSUFFICIENT_DATA", request.AlarmDescription, request.Threshold);
    }

    public async Task<List<AlarmInfo>> ListAlarmsAsync(string? alarmNamePrefix = null, CancellationToken ct = default)
    {
        var req = new DescribeAlarmsRequest();
        if (alarmNamePrefix is not null) req.AlarmNamePrefix = alarmNamePrefix;
        var r = await cw.DescribeAlarmsAsync(req, ct);
        return r.MetricAlarms.Select(a => new AlarmInfo(a.AlarmName, a.AlarmArn, a.StateValue?.Value, a.AlarmDescription, a.Threshold)).ToList();
    }

    public async Task DeleteAlarmAsync(string alarmName, CancellationToken ct = default)
    {
        await cw.DeleteAlarmsAsync(new DeleteAlarmsRequest { AlarmNames = [alarmName] }, ct);
    }
}

public class CloudWatchLogsService(IAmazonCloudWatchLogs cwl, ILogger<CloudWatchLogsService> logger) : ICloudWatchLogsService
{
    public async Task CreateLogGroupAsync(CreateLogGroupRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating log group: {Name}", request.LogGroupName);
        await cwl.CreateLogGroupAsync(new Amazon.CloudWatchLogs.Model.CreateLogGroupRequest
        {
            LogGroupName = request.LogGroupName
        }, ct);
        if (request.RetentionDays.HasValue)
            await cwl.PutRetentionPolicyAsync(new Amazon.CloudWatchLogs.Model.PutRetentionPolicyRequest
            {
                LogGroupName    = request.LogGroupName,
                RetentionInDays = request.RetentionDays.Value
            }, ct);
    }

    public async Task<List<LogGroupInfo>> ListLogGroupsAsync(string? prefix = null, CancellationToken ct = default)
    {
        var req = new Amazon.CloudWatchLogs.Model.DescribeLogGroupsRequest();
        if (prefix is not null) req.LogGroupNamePrefix = prefix;
        var r = await cwl.DescribeLogGroupsAsync(req, ct);
        return r.LogGroups.Select(g => new LogGroupInfo(
            g.LogGroupName,
            g.CreationTime == default(DateTime) ? null : (DateTime?)g.CreationTime,
            g.StoredBytes)).ToList();
    }

    public async Task CreateLogStreamAsync(CreateLogStreamRequest request, CancellationToken ct = default)
    {
        await cwl.CreateLogStreamAsync(new Amazon.CloudWatchLogs.Model.CreateLogStreamRequest
        {
            LogGroupName  = request.LogGroupName,
            LogStreamName = request.LogStreamName
        }, ct);
    }

    public async Task PutLogEventsAsync(PutLogEventsRequest request, CancellationToken ct = default)
    {
        var events = request.Events.Select(e => new Amazon.CloudWatchLogs.Model.InputLogEvent
        {
            Timestamp = e.Timestamp,
            Message   = e.Message
        }).ToList();
        await cwl.PutLogEventsAsync(new Amazon.CloudWatchLogs.Model.PutLogEventsRequest
        {
            LogGroupName  = request.LogGroupName,
            LogStreamName = request.LogStreamName,
            LogEvents     = events
        }, ct);
    }

    public async Task<GetLogEventsResponse> GetLogEventsAsync(GetLogEventsRequest request, CancellationToken ct = default)
    {
        var req = new Amazon.CloudWatchLogs.Model.GetLogEventsRequest
        {
            LogGroupName  = request.LogGroupName,
            LogStreamName = request.LogStreamName,
            Limit         = request.Limit
        };
        if (request.StartTime.HasValue) req.StartTime = request.StartTime.Value;
        if (request.EndTime.HasValue)   req.EndTime   = request.EndTime.Value;
        var r = await cwl.GetLogEventsAsync(req, ct);
        var events = r.Events.Select(e => new LogEventInfo(e.Timestamp, e.Message)).ToList();
        return new GetLogEventsResponse(events, events.Count);
    }

    public async Task DeleteLogGroupAsync(string logGroupName, CancellationToken ct = default)
    {
        await cwl.DeleteLogGroupAsync(new Amazon.CloudWatchLogs.Model.DeleteLogGroupRequest
        {
            LogGroupName = logGroupName
        }, ct);
    }
}
