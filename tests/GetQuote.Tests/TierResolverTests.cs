using FluentAssertions;
using GetQuote.RateLimiting;

namespace GetQuote.Tests;

public class TierResolverTests
{
    private static TierResolver CreateResolver() => new(new Dictionary<string, RateLimitTier>
    {
        ["standard-key"] = RateLimitTier.Standard,
        ["premium-key"] = RateLimitTier.Premium
    });

    [Fact]
    public void Resolve_WithKnownStandardKey_ReturnsStandardTier()
    {
        var resolver = CreateResolver();

        var tier = resolver.Resolve("standard-key");

        tier.Should().Be(RateLimitTier.Standard);
    }

    [Fact]
    public void Resolve_WithKnownPremiumKey_ReturnsPremiumTier()
    {
        var resolver = CreateResolver();

        var tier = resolver.Resolve("premium-key");

        tier.Should().Be(RateLimitTier.Premium);
    }

    [Fact]
    public void Resolve_WithUnknownKey_FailsClosedToFreeTier()
    {
        var resolver = CreateResolver();

        var tier = resolver.Resolve("some-key-not-in-the-map");

        tier.Should().Be(RateLimitTier.Free);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_WithMissingOrBlankKey_FailsClosedToFreeTier(string? apiKey)
    {
        var resolver = CreateResolver();

        var tier = resolver.Resolve(apiKey);

        tier.Should().Be(RateLimitTier.Free);
    }
}
