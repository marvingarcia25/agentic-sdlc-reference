using FluentAssertions;
using GetQuote.RateLimiting;

namespace GetQuote.Tests;

public class InMemorySlidingWindowStoreTests
{
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(60);

    [Fact]
    public void RecordAndCountWithinWindow_FirstRequest_ReturnsCountOfOne()
    {
        var store = new InMemorySlidingWindowStore();
        var now = DateTimeOffset.UtcNow;

        var count = store.RecordAndCountWithinWindow("key-a", now, Window);

        count.Should().Be(1);
    }

    [Fact]
    public void RecordAndCountWithinWindow_MultipleRequestsInsideWindow_AccumulatesCount()
    {
        var store = new InMemorySlidingWindowStore();
        var now = DateTimeOffset.UtcNow;

        store.RecordAndCountWithinWindow("key-a", now, Window);
        store.RecordAndCountWithinWindow("key-a", now.AddSeconds(10), Window);
        var count = store.RecordAndCountWithinWindow("key-a", now.AddSeconds(20), Window);

        count.Should().Be(3);
    }

    [Fact]
    public void RecordAndCountWithinWindow_RequestOutsideWindow_EvictsExpiredEntries()
    {
        var store = new InMemorySlidingWindowStore();
        var now = DateTimeOffset.UtcNow;

        store.RecordAndCountWithinWindow("key-a", now, Window);
        store.RecordAndCountWithinWindow("key-a", now.AddSeconds(5), Window);

        // This request lands 66 seconds after the first two, sliding the window
        // (which starts at request time - 60s) past both - only this request
        // itself should remain in the count.
        var count = store.RecordAndCountWithinWindow("key-a", now.AddSeconds(66), Window);

        count.Should().Be(1);
    }

    [Fact]
    public void RecordAndCountWithinWindow_DifferentKeys_AreTrackedIndependently()
    {
        var store = new InMemorySlidingWindowStore();
        var now = DateTimeOffset.UtcNow;

        store.RecordAndCountWithinWindow("key-a", now, Window);
        store.RecordAndCountWithinWindow("key-a", now, Window);
        var countForKeyB = store.RecordAndCountWithinWindow("key-b", now, Window);

        countForKeyB.Should().Be(1);
    }
}
