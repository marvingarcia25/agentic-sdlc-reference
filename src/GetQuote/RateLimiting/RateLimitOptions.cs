namespace GetQuote.RateLimiting;

/// <summary>
/// Per-tier sliding-window limits, bound from the "RateLimiting" section of
/// configuration (see host.json / local.settings.json / app settings).
/// </summary>
public sealed class RateLimitOptions
{
    public const string SectionName = "RateLimiting";

    /// <summary>Length of the sliding window, in seconds, applied to every tier.</summary>
    public int WindowSeconds { get; set; } = 60;

    public TierLimits Free { get; set; } = new() { MaxRequestsPerWindow = 5 };

    public TierLimits Standard { get; set; } = new() { MaxRequestsPerWindow = 60 };

    public TierLimits Premium { get; set; } = new() { MaxRequestsPerWindow = 600 };

    /// <summary>Looks up the configured limit for a given tier.</summary>
    public TierLimits GetLimitsFor(RateLimitTier tier) => tier switch
    {
        RateLimitTier.Premium => Premium,
        RateLimitTier.Standard => Standard,
        _ => Free
    };
}

/// <summary>Maximum number of requests permitted within one window for a tier.</summary>
public sealed class TierLimits
{
    public int MaxRequestsPerWindow { get; set; }
}
