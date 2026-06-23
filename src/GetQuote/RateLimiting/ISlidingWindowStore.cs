namespace GetQuote.RateLimiting;

/// <summary>
/// Tracks request timestamps per key so a sliding window count can be
/// computed. Abstracted behind an interface so <see cref="RateLimitPolicy"/>
/// can be unit-tested with an in-memory fake and a controllable clock.
/// </summary>
public interface ISlidingWindowStore
{
    /// <summary>
    /// Records a request for <paramref name="key"/> at <paramref name="timestamp"/>
    /// and returns the number of requests recorded for that key within
    /// <paramref name="window"/> ending at <paramref name="timestamp"/>, including
    /// the request just recorded.
    /// </summary>
    int RecordAndCountWithinWindow(string key, DateTimeOffset timestamp, TimeSpan window);
}
