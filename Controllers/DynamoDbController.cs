using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class DynamoDbController(IDynamoDbService dynamo, ILogger<DynamoDbController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }

    [HttpPost("tables")] public async Task<IActionResult> CreateTable([FromBody] CreateDynamoTableRequest r, CancellationToken ct) { try { return StatusCode(201, await dynamo.CreateTableAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("tables")] public async Task<IActionResult> ListTables(CancellationToken ct) { try { return Ok(await dynamo.ListTablesAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("tables/{tableName}")] public async Task<IActionResult> DescribeTable(string tableName, CancellationToken ct) { try { return Ok(await dynamo.DescribeTableAsync(tableName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("tables/{tableName}/items")] public async Task<IActionResult> PutItem(string tableName, [FromBody] DynamoPutItemRequest r, CancellationToken ct) { try { await dynamo.PutItemAsync(r with { TableName = tableName }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("tables/{tableName}/items/get")] public async Task<IActionResult> GetItem(string tableName, [FromBody] DynamoGetItemRequest r, CancellationToken ct) { try { return Ok(await dynamo.GetItemAsync(r with { TableName = tableName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpPost("tables/{tableName}/scan")] public async Task<IActionResult> Scan(string tableName, [FromBody] DynamoScanRequest r, CancellationToken ct) { try { return Ok(await dynamo.ScanAsync(r with { TableName = tableName }, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("tables/{tableName}/items")] public async Task<IActionResult> DeleteItem(string tableName, [FromBody] DynamoDeleteItemRequest r, CancellationToken ct) { try { await dynamo.DeleteItemAsync(r with { TableName = tableName }, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("tables/{tableName}")] public async Task<IActionResult> DeleteTable(string tableName, CancellationToken ct) { try { await dynamo.DeleteTableAsync(tableName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
