using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface ISchedulerService
{
    Task<ScheduleGroupInfo> CreateScheduleGroupAsync(CreateScheduleGroupRequest request, CancellationToken ct = default);
    Task<List<ScheduleGroupInfo>> ListScheduleGroupsAsync(CancellationToken ct = default);
    Task<ScheduleInfo> CreateScheduleAsync(CreateScheduleRequest request, CancellationToken ct = default);
    Task<List<ScheduleInfo>> ListSchedulesAsync(string? groupName = null, CancellationToken ct = default);
    Task<ScheduleInfo> GetScheduleAsync(string name, string groupName, CancellationToken ct = default);
    Task DeleteScheduleAsync(string name, string groupName, CancellationToken ct = default);
    Task DeleteScheduleGroupAsync(string name, CancellationToken ct = default);
}
