namespace GetQuote.RateLimiting;

/// <summary>
/// Plain, host-independent decision logic for the GetQuote rate limiter:
/// resolves the caller's tier, looks up that tier's limit, and checks the
/// sliding window count against it. Deliberately has no dependency on the
/// Functions host or HTTP types so it can be unit-tested in isolation.
/// </summary>
public sealed class RateLimitPolicy
{
    private readonly TierResolver _tierResolver;
    private readonly RateLimitOptions _options;
    private readonly ISlidingWindowStore _slidingWindowStore;

    public RateLimitPolicy(TierResolver tierResolver, RateLimitOptions options, ISlidingWindowStore slidingWindowStore)
    {
        _tierResolver = tierResolver;
        _options = options;
        _slidingWindowStore = slidingWindowStore;
    }

    /// <summary>
    /// Evaluates whether a request from <paramref name="apiKey"/> at
    /// <paramref name="requestTimestamp"/> is allowed under its tier's
    /// sliding-window limit.
    /// </summary>
    public RateLimitDecision Evaluate(string? apiKey, DateTimeOffset requestTimestamp)
    {
        var tier = _tierResolver.Resolve(apiKey);
        var limits = _options.GetLimitsFor(tier);
        var window = TimeSpan.FromSeconds(_options.WindowSeconds);

        var windowKey = apiKey ?? string.Empty;
        var requestCountInWindow = _slidingWindowStore.RecordAndCountWithinWindow(windowKey, requestTimestamp, window);

        if (requestCountInWindow <= limits.MaxRequestsPerWindow)
        {
            return RateLimitDecision.Allow(tier, limits.MaxRequestsPerWindow, requestCountInWindow);
        }

        return RateLimitDecision.Deny(tier, limits.MaxRequestsPerWindow, requestCountInWindow, window);
    }
}
