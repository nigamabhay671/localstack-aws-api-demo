using Amazon.ResourceGroups;
using Amazon.ResourceGroupsTaggingAPI;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class ResourceGroupsService(IAmazonResourceGroups rg, ILogger<ResourceGroupsService> logger) : IResourceGroupsService
{
    public async Task<ResourceGroupInfo> CreateGroupAsync(CreateResourceGroupRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Creating resource group: {Name}", request.Name);
        var r = await rg.CreateGroupAsync(new Amazon.ResourceGroups.Model.CreateGroupRequest
        {
            Name        = request.Name,
            Description = request.Description,
            ResourceQuery = new Amazon.ResourceGroups.Model.ResourceQuery
            {
                Type  = Amazon.ResourceGroups.QueryType.TAG_FILTERS_1_0,
                Query = request.ResourceQuery
            }
        }, ct);
        var g = r.Group;
        return new ResourceGroupInfo(g.Name, g.GroupArn, g.Description);
    }

    public async Task<List<ResourceGroupInfo>> ListGroupsAsync(CancellationToken ct = default)
    {
        var r = await rg.ListGroupsAsync(new Amazon.ResourceGroups.Model.ListGroupsRequest(), ct);
        return r.Groups.Select(g => new ResourceGroupInfo(g.Name, g.GroupArn, g.Description)).ToList();
    }

    public async Task<List<ResourceGroupResource>> ListGroupResourcesAsync(string groupName, CancellationToken ct = default)
    {
        var r = await rg.ListGroupResourcesAsync(new Amazon.ResourceGroups.Model.ListGroupResourcesRequest
        {
            GroupName = groupName
        }, ct);
        return r.ResourceIdentifiers.Select(ri => new ResourceGroupResource(ri.ResourceArn, ri.ResourceType, null)).ToList();
    }

    public async Task DeleteGroupAsync(string groupName, CancellationToken ct = default)
    {
        await rg.DeleteGroupAsync(new Amazon.ResourceGroups.Model.DeleteGroupRequest { GroupName = groupName }, ct);
    }
}

public class ResourceGroupsTaggingService(IAmazonResourceGroupsTaggingAPI tagging, ILogger<ResourceGroupsTaggingService> logger) : IResourceGroupsTaggingService
{
    public async Task TagResourcesAsync(TagResourcesRequest request, CancellationToken ct = default)
    {
        await tagging.TagResourcesAsync(new Amazon.ResourceGroupsTaggingAPI.Model.TagResourcesRequest
        {
            ResourceARNList = request.ResourceArns,
            Tags            = request.Tags
        }, ct);
    }

    public async Task<List<TaggedResourceInfo>> GetResourcesAsync(GetTaggedResourcesRequest request, CancellationToken ct = default)
    {
        var req = new Amazon.ResourceGroupsTaggingAPI.Model.GetResourcesRequest();
        if (request.TagFilters?.Count > 0)
            req.TagFilters = request.TagFilters.Select(f =>
            {
                var parts = f.Split('=', 2);
                return new Amazon.ResourceGroupsTaggingAPI.Model.TagFilter { Key = parts[0], Values = parts.Length > 1 ? [parts[1]] : [] };
            }).ToList();
        if (request.ResourceTypeFilters?.Count > 0)
            req.ResourceTypeFilters = request.ResourceTypeFilters;
        var r = await tagging.GetResourcesAsync(req, ct);
        return r.ResourceTagMappingList.Select(res => new TaggedResourceInfo(res.ResourceARN, res.Tags.ToDictionary(t => t.Key, t => t.Value))).ToList();
    }

    public async Task UntagResourcesAsync(List<string> resourceArns, List<string> tagKeys, CancellationToken ct = default)
    {
        await tagging.UntagResourcesAsync(new Amazon.ResourceGroupsTaggingAPI.Model.UntagResourcesRequest
        {
            ResourceARNList = resourceArns,
            TagKeys         = tagKeys
        }, ct);
    }
}
