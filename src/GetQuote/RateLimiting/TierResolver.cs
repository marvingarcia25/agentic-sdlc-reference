namespace GetQuote.RateLimiting;

/// <summary>
/// Resolves an inbound <c>x-api-key</c> value to a <see cref="RateLimitTier"/>.
/// Keys are looked up in a configured map; any key that is missing, blank, or
/// not present in the map fails closed to <see cref="RateLimitTier.Free"/> -
/// the strictest tier - so an unrecognized caller never gets more headroom
/// than a known free-tier caller.
/// </summary>
public sealed class TierResolver
{
    private readonly IReadOnlyDictionary<string, RateLimitTier> _apiKeyToTier;

    public TierResolver(IReadOnlyDictionary<string, RateLimitTier> apiKeyToTier)
    {
        _apiKeyToTier = apiKeyToTier;
    }

    public RateLimitTier Resolve(string? apiKey)
    {
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return RateLimitTier.Free;
        }

        return _apiKeyToTier.TryGetValue(apiKey, out var tier)
            ? tier
            : RateLimitTier.Free;
    }
}
