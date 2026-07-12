using LocalStackApp.Models;

namespace LocalStackApp.Services;

public interface IResourceGroupsService
{
    Task<ResourceGroupInfo> CreateGroupAsync(CreateResourceGroupRequest request, CancellationToken ct = default);
    Task<List<ResourceGroupInfo>> ListGroupsAsync(CancellationToken ct = default);
    Task<List<ResourceGroupResource>> ListGroupResourcesAsync(string groupName, CancellationToken ct = default);
    Task DeleteGroupAsync(string groupName, CancellationToken ct = default);
}

public interface IResourceGroupsTaggingService
{
    Task TagResourcesAsync(TagResourcesRequest request, CancellationToken ct = default);
    Task<List<TaggedResourceInfo>> GetResourcesAsync(GetTaggedResourcesRequest request, CancellationToken ct = default);
    Task UntagResourcesAsync(List<string> resourceArns, List<string> tagKeys, CancellationToken ct = default);
}
