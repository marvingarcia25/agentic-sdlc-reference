namespace GetQuote.RateLimiting;

/// <summary>
/// RFC 7807 problem-details body returned with HTTP 429 when a rate limit
/// is exceeded.
/// </summary>
public sealed record RateLimitProblemDetails
{
    public string Type { get; init; } = "https://httpstatuses.io/429";
    public string Title { get; init; } = "Too Many Requests";
    public int Status { get; init; } = 429;
    public required string Detail { get; init; }

    public static RateLimitProblemDetails FromDecision(RateLimitDecision decision) => new()
    {
        Detail = $"Rate limit exceeded for tier '{decision.Tier}'. " +
                 $"Limit is {decision.MaxRequestsPerWindow} requests per window; " +
                 $"retry after {decision.RetryAfter?.TotalSeconds:F0} seconds."
    };
}
