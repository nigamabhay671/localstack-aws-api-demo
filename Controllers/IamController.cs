using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/[controller]")][Produces("application/json")]
public class IamController(IIamService iam, ILogger<IamController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("users")] public async Task<IActionResult> CreateUser([FromBody] CreateIamUserRequest r, CancellationToken ct) { try { return StatusCode(201, await iam.CreateUserAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("users")] public async Task<IActionResult> ListUsers(CancellationToken ct) { try { return Ok(await iam.ListUsersAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("roles")] public async Task<IActionResult> CreateRole([FromBody] CreateIamRoleRequest r, CancellationToken ct) { try { return StatusCode(201, await iam.CreateRoleAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("roles")] public async Task<IActionResult> ListRoles(CancellationToken ct) { try { return Ok(await iam.ListRolesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("policies")] public async Task<IActionResult> CreatePolicy([FromBody] CreateIamPolicyRequest r, CancellationToken ct) { try { return StatusCode(201, await iam.CreatePolicyAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("policies")] public async Task<IActionResult> ListPolicies([FromQuery] bool localOnly = true, CancellationToken ct = default) { try { return Ok(await iam.ListPoliciesAsync(localOnly, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("roles/attach-policy")] public async Task<IActionResult> AttachRolePolicy([FromBody] AttachRolePolicyRequest r, CancellationToken ct) { try { await iam.AttachRolePolicyAsync(r, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("users/{userName}/access-keys")] public async Task<IActionResult> CreateAccessKey(string userName, CancellationToken ct) { try { return StatusCode(201, await iam.CreateAccessKeyAsync(new CreateAccessKeyRequest(userName), ct)); } catch (Exception ex) { return Err(ex); } }
}
