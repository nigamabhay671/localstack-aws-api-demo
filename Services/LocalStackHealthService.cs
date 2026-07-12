using System.Text.Json;
using System.Text.Json.Serialization;
using LocalStackApp.Models;

namespace LocalStackApp.Services;

public class LocalStackHealthService(
    HttpClient httpClient,
    ILogger<LocalStackHealthService> logger) : ILocalStackHealthService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<LocalStackHealthResponse> GetHealthAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetAsync("/_localstack/health", cancellationToken);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            var raw     = JsonSerializer.Deserialize<LocalStackRawHealth>(content, JsonOptions);

            var services  = raw?.Services ?? [];
            var isHealthy = services.Count > 0 && services.Values.All(v =>
                v.Equals("available", StringComparison.OrdinalIgnoreCase) ||
                v.Equals("running",   StringComparison.OrdinalIgnoreCase));

            return new LocalStackHealthResponse
            {
                Services  = services,
                Version   = raw?.Version,
                IsHealthy = isHealthy,
                CheckedAt = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to reach LocalStack health endpoint");
            return new LocalStackHealthResponse
            {
                Services  = new Dictionary<string, string> { ["error"] = ex.Message },
                IsHealthy = false,
                CheckedAt = DateTime.UtcNow
            };
        }
    }

    public async Task<bool> IsServiceHealthyAsync(string serviceName, CancellationToken cancellationToken = default)
    {
        var health = await GetHealthAsync(cancellationToken);
        return health.Services.TryGetValue(serviceName, out var status)
            && (status.Equals("available", StringComparison.OrdinalIgnoreCase)
             || status.Equals("running",   StringComparison.OrdinalIgnoreCase));
    }

    private sealed class LocalStackRawHealth
    {
        [JsonPropertyName("services")]
        public Dictionary<string, string>? Services { get; set; }

        [JsonPropertyName("version")]
        public string? Version { get; set; }
    }
}
