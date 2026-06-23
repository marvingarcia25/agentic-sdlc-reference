namespace GetQuote.Quotes;

/// <summary>Response payload returned by the GetQuote function on success.</summary>
public sealed record QuoteResponse(string Symbol, decimal Price, DateTimeOffset AsOf);
