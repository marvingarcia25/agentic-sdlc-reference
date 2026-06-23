namespace GetQuote.Quotes;

/// <summary>
/// Produces a deterministic, synthetic price for a symbol. The GetQuote
/// reference template's focus is the rate-limiting golden path, not real
/// market data, so this stands in for a real quote provider.
/// </summary>
public sealed class SyntheticQuoteService : IQuoteService
{
    public QuoteResponse GetQuote(string symbol)
    {
        var normalizedSymbol = symbol.Trim().ToUpperInvariant();
        var syntheticPrice = 100m + (normalizedSymbol.Sum(c => c) % 100);

        return new QuoteResponse(normalizedSymbol, syntheticPrice, DateTimeOffset.UtcNow);
    }
}
