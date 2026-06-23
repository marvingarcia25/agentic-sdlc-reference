namespace GetQuote.RateLimiting;

/// <summary>Outcome of evaluating a request against the rate limit policy.</summary>
public sealed record RateLimitDecision
{
    public required bool IsAllowed { get; init; }
    public required RateLimitTier Tier { get; init; }
    public required int MaxRequestsPerWindow { get; init; }
    public required int RequestCountInWindow { get; init; }

    /// <summary>How long the caller should wait before retrying. Only set when denied.</summary>
    public TimeSpan? RetryAfter { get; init; }

    public static RateLimitDecision Allow(RateLimitTier tier, int maxRequestsPerWindow, int requestCountInWindow) =>
        new()
        {
            IsAllowed = true,
            Tier = tier,
            MaxRequestsPerWindow = maxRequestsPerWindow,
            RequestCountInWindow = requestCountInWindow
        };

    public static RateLimitDecision Deny(RateLimitTier tier, int maxRequestsPerWindow, int requestCountInWindow, TimeSpan retryAfter) =>
        new()
        {
            IsAllowed = false,
            Tier = tier,
            MaxRequestsPerWindow = maxRequestsPerWindow,
            RequestCountInWindow = requestCountInWindow,
            RetryAfter = retryAfter
        };
}
