using FluentAssertions;
using GetQuote.RateLimiting;

namespace GetQuote.Tests;

public class RateLimitPolicyTests
{
    private const string StandardApiKey = "standard-key";
    private const string PremiumApiKey = "premium-key";

    private static RateLimitOptions CreateOptions() => new()
    {
        WindowSeconds = 60,
        Free = new TierLimits { MaxRequestsPerWindow = 2 },
        Standard = new TierLimits { MaxRequestsPerWindow = 5 },
        Premium = new TierLimits { MaxRequestsPerWindow = 10 }
    };

    private static TierResolver CreateResolver() => new(new Dictionary<string, RateLimitTier>
    {
        [StandardApiKey] = RateLimitTier.Standard,
        [PremiumApiKey] = RateLimitTier.Premium
    });

    private static RateLimitPolicy CreatePolicy(RateLimitOptions? options = null) =>
        new(CreateResolver(), options ?? CreateOptions(), new InMemorySlidingWindowStore());

    [Fact]
    public void Evaluate_WhenRequestCountIsUnderTierLimit_Allows()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        var decision = policy.Evaluate(StandardApiKey, now);

        decision.IsAllowed.Should().BeTrue();
        decision.Tier.Should().Be(RateLimitTier.Standard);
        decision.MaxRequestsPerWindow.Should().Be(5);
        decision.RequestCountInWindow.Should().Be(1);
    }

    [Fact]
    public void Evaluate_WhenRequestCountReachesTierLimit_StillAllows()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        // Free tier limit is 2 - the 2nd request should still be allowed.
        policy.Evaluate(null, now);
        var decision = policy.Evaluate(null, now.AddSeconds(1));

        decision.IsAllowed.Should().BeTrue();
        decision.RequestCountInWindow.Should().Be(2);
    }

    [Fact]
    public void Evaluate_WhenRequestCountExceedsTierLimit_Denies()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        // Free tier limit is 2 - the 3rd request within the window must be denied.
        policy.Evaluate(null, now);
        policy.Evaluate(null, now.AddSeconds(1));
        var decision = policy.Evaluate(null, now.AddSeconds(2));

        decision.IsAllowed.Should().BeFalse();
        decision.Tier.Should().Be(RateLimitTier.Free);
        decision.RequestCountInWindow.Should().Be(3);
        decision.RetryAfter.Should().Be(TimeSpan.FromSeconds(60));
    }

    [Fact]
    public void Evaluate_WhenRequestFallsOutsideSlidingWindow_AllowsAgain()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        policy.Evaluate(null, now);
        policy.Evaluate(null, now.AddSeconds(1));

        // 66 seconds later, the first two requests have slid out of the 60s window.
        var decision = policy.Evaluate(null, now.AddSeconds(66));

        decision.IsAllowed.Should().BeTrue();
        decision.RequestCountInWindow.Should().Be(1);
    }

    [Fact]
    public void Evaluate_WithUnknownApiKey_FailsClosedToFreeTierLimit()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        var decision = policy.Evaluate("a-key-that-does-not-exist", now);

        decision.Tier.Should().Be(RateLimitTier.Free);
        decision.MaxRequestsPerWindow.Should().Be(2);
    }

    [Fact]
    public void Evaluate_PremiumTierHasHigherLimitThanStandardTier()
    {
        var policy = CreatePolicy();
        var now = DateTimeOffset.UtcNow;

        // Exhaust the standard tier's limit of 5; premium key is unaffected since
        // each API key is tracked independently in the sliding window store.
        for (var i = 0; i < 5; i++)
        {
            policy.Evaluate(StandardApiKey, now.AddSeconds(i));
        }
        var standardDecision = policy.Evaluate(StandardApiKey, now.AddSeconds(5));
        var premiumDecision = policy.Evaluate(PremiumApiKey, now.AddSeconds(5));

        standardDecision.IsAllowed.Should().BeFalse();
        premiumDecision.IsAllowed.Should().BeTrue();
    }
}
