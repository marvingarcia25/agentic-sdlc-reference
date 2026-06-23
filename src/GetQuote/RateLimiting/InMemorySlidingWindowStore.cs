using System.Collections.Concurrent;

namespace GetQuote.RateLimiting;

/// <summary>
/// Process-local sliding window store keyed by API key. Suitable for a single
/// Function instance; a production multi-instance deployment would back this
/// with a shared store (e.g. Redis) behind the same <see cref="ISlidingWindowStore"/>
/// contract.
/// </summary>
public sealed class InMemorySlidingWindowStore : ISlidingWindowStore
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<DateTimeOffset>> _requestsByKey = new();

    public int RecordAndCountWithinWindow(string key, DateTimeOffset timestamp, TimeSpan window)
    {
        var requestTimestamps = _requestsByKey.GetOrAdd(key, _ => new ConcurrentQueue<DateTimeOffset>());
        requestTimestamps.Enqueue(timestamp);

        var windowStart = timestamp - window;
        EvictExpiredEntries(requestTimestamps, windowStart);

        return requestTimestamps.Count;
    }

    private static void EvictExpiredEntries(ConcurrentQueue<DateTimeOffset> requestTimestamps, DateTimeOffset windowStart)
    {
        while (requestTimestamps.TryPeek(out var oldest) && oldest < windowStart)
        {
            requestTimestamps.TryDequeue(out _);
        }
    }
}
