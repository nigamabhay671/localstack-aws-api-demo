using LocalStackApp.Models;
using LocalStackApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace LocalStackApp.Controllers;

[ApiController][Route("api/opensearch")][Produces("application/json")]
public class OpenSearchController(IOpenSearchService os, ILogger<OpenSearchController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("domains")] public async Task<IActionResult> Create([FromBody] CreateOpenSearchDomainRequest r, CancellationToken ct) { try { return StatusCode(201, await os.CreateDomainAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await os.ListDomainsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains/{domainName}")] public async Task<IActionResult> Describe(string domainName, CancellationToken ct) { try { return Ok(await os.DescribeDomainAsync(domainName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("domains/{domainName}")] public async Task<IActionResult> Delete(string domainName, CancellationToken ct) { try { await os.DeleteDomainAsync(domainName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}

[ApiController][Route("api/elasticsearch")][Produces("application/json")]
public class ElasticsearchController(IElasticsearchService es, ILogger<ElasticsearchController> logger) : ControllerBase
{
    private IActionResult Err(Exception ex) { logger.LogError(ex, ex.Message); return StatusCode(500, new ProblemDetails { Title = ex.Message }); }
    [HttpPost("domains")] public async Task<IActionResult> Create([FromBody] CreateEsDomainRequest r, CancellationToken ct) { try { return StatusCode(201, await es.CreateDomainAsync(r, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains")] public async Task<IActionResult> List(CancellationToken ct) { try { return Ok(await es.ListDomainsAsync(ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpGet("domains/{domainName}")] public async Task<IActionResult> Describe(string domainName, CancellationToken ct) { try { return Ok(await es.DescribeDomainAsync(domainName, ct)); } catch (Exception ex) { return Err(ex); } }
    [HttpDelete("domains/{domainName}")] public async Task<IActionResult> Delete(string domainName, CancellationToken ct) { try { await es.DeleteDomainAsync(domainName, ct); return NoContent(); } catch (Exception ex) { return Err(ex); } }
}
