using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/resource-groups")][Produces("application/json")]
public class ResourceGroupsController(IResourceGroupsService rg, ILogger<ResourceGroupsController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("groups")] public async Task<IActionResult> Create([FromBody] CreateResourceGroupRequest r, CancellationToken ct) { try { return StatusCode(201, await rg.CreateGroupAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("groups")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await rg.ListGroupsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("groups/{groupName}/resources")] public async Task<IActionResult> Resources(string groupName, CancellationToken ct) { try { return Ok(await rg.ListGroupResourcesAsync(groupName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("groups/{groupName}")] public async Task<IActionResult> Delete(string groupName, CancellationToken ct) { try { await rg.DeleteGroupAsync(groupName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}

[ApiController][Route("api/resource-tagging")][Produces("application/json")]
public class ResourceTaggingController(IResourceGroupsTaggingService tagging, ILogger<ResourceTaggingController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("tag")] public async Task<IActionResult> Tag([FromBody] TagResourcesRequest r, CancellationToken ct) { try { await tagging.TagResourcesAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("resources")] public async Task<IActionResult> GetResources([FromBody] GetTaggedResourcesRequest r, CancellationToken ct) { try { return Ok(await tagging.GetResourcesAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("untag")] public async Task<IActionResult> Untag([FromBody] UntagRequest r, CancellationToken ct) { try { await tagging.UntagResourcesAsync(r.ResourceArns, r.TagKeys, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}

public record UntagRequest(List<string> ResourceArns, List<string> TagKeys);
