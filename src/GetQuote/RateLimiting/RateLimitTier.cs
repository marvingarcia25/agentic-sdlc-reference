namespace GetQuote.RateLimiting;

/// <summary>
/// Subscription tiers that determine how many requests an API key may make
/// within a sliding window. Order matters: <see cref="Free"/> is the
/// fail-closed default for unrecognized or missing API keys.
/// </summary>
public enum RateLimitTier
{
    Free,
    Standard,
    Premium
}
