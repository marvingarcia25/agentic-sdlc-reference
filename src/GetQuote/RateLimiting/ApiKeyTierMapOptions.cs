namespace GetQuote.RateLimiting;

/// <summary>
/// Configured mapping of API key to subscription tier, bound from the
/// "ApiKeyTiers" section of configuration. In a production deployment this
/// would be backed by a real identity/subscription store; here it is
/// configuration-driven to keep the reference template runnable without
/// external dependencies.
/// </summary>
public sealed class ApiKeyTierMapOptions : Dictionary<string, RateLimitTier>
{
    public const string SectionName = "ApiKeyTiers";
}
