using Amazon.Scheduler;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class SchedulerService(IAmazonScheduler scheduler, ILogger<SchedulerService> logger) : ISchedulerService
{
    public async Task<ScheduleGroupInfo> CreateScheduleGroupAsync(CreateScheduleGroupRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating schedule group: {Name}", request.Name);
        var r = await scheduler.CreateScheduleGroupAsync(new Amazon.Scheduler.Model.CreateScheduleGroupRequest
        {
            Name = request.Name
        }, ct);
        return new ScheduleGroupInfo(request.Name, r.ScheduleGroupArn, "ACTIVE", DateTime.UtcNow);
    }

    public async Task<List<ScheduleGroupInfo>> ListScheduleGroupsAsync(CancellationToken ct = default)
    {
        var r = await scheduler.ListScheduleGroupsAsync(new Amazon.Scheduler.Model.ListScheduleGroupsRequest(), ct);
        return r.ScheduleGroups.Select(g => new ScheduleGroupInfo(g.Name, g.Arn, g.State?.Value, g.CreationDate)).ToList();
    }

    public async Task<ScheduleInfo> CreateScheduleAsync(CreateScheduleRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating schedule: {Name} in group {Group}", request.Name, request.GroupName);
        var r = await scheduler.CreateScheduleAsync(new Amazon.Scheduler.Model.CreateScheduleRequest
        {
            Name               = request.Name,
            GroupName          = request.GroupName,
            ScheduleExpression = request.ScheduleExpression,
            Description        = request.Description,
            State              = Amazon.Scheduler.ScheduleState.FindValue(request.State),
            FlexibleTimeWindow = new Amazon.Scheduler.Model.FlexibleTimeWindow
            {
                Mode = Amazon.Scheduler.FlexibleTimeWindowMode.FindValue(request.FlexibleTimeWindowMode)
            },
            Target = new Amazon.Scheduler.Model.Target
            {
                Arn    = request.TargetArn,
                RoleArn = request.RoleArn,
                Input  = request.TargetInput
            }
        }, ct);
        return new ScheduleInfo(request.Name, request.GroupName, r.ScheduleArn, request.State, request.ScheduleExpression, request.Description);
    }

    public async Task<List<ScheduleInfo>> ListSchedulesAsync(string? groupName = null, CancellationToken ct = default)
    {
        var req = new Amazon.Scheduler.Model.ListSchedulesRequest();
        if (groupName is not null) req.GroupName = groupName;
        var r = await scheduler.ListSchedulesAsync(req, ct);
        return r.Schedules.Select(s => new ScheduleInfo(s.Name, s.GroupName, s.Arn, s.State?.Value, null, null)).ToList();
    }

    public async Task<ScheduleInfo> GetScheduleAsync(string name, string groupName, CancellationToken ct = default)
    {
        var r = await scheduler.GetScheduleAsync(new Amazon.Scheduler.Model.GetScheduleRequest
        {
            Name      = name,
            GroupName = groupName
        }, ct);
        return new ScheduleInfo(r.Name, r.GroupName, r.Arn, r.State?.Value, r.ScheduleExpression, r.Description);
    }

    public async Task DeleteScheduleAsync(string name, string groupName, CancellationToken ct = default)
    {
        await scheduler.DeleteScheduleAsync(new Amazon.Scheduler.Model.DeleteScheduleRequest
        {
            Name      = name,
            GroupName = groupName
        }, ct);
    }

    public async Task DeleteScheduleGroupAsync(string name, CancellationToken ct = default)
    {
        await scheduler.DeleteScheduleGroupAsync(new Amazon.Scheduler.Model.DeleteScheduleGroupRequest { Name = name }, ct);
    }
}
