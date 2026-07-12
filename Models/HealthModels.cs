namespace LocalStackApp.Models;

public record LocalStackHealthResponse
{
    public Dictionary<string, string> Services { get; init; } = [];
    public string? Version { get; init; }
    public bool IsHealthy { get; init; }
    public DateTime CheckedAt { get; init; } = DateTime.UtcNow;
}

public record ServiceHealthResponse(
    string Service,
    bool IsHealthy,
    DateTime CheckedAt);
