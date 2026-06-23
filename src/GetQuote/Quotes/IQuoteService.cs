namespace GetQuote.Quotes;

/// <summary>Looks up a quote for a ticker symbol.</summary>
public interface IQuoteService
{
    QuoteResponse GetQuote(string symbol);
}
