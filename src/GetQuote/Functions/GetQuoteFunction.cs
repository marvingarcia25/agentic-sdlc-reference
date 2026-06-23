using System.Net;
using GetQuote.Quotes;
using GetQuote.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace GetQuote.Functions;

/// <summary>
/// HTTP-triggered function returning a quote for a ticker symbol. Requests
/// are rate-limited per <c>x-api-key</c> using a sliding window with
/// per-tier limits; callers over their limit receive 429 with a
/// Retry-After header and an application/problem+json body.
/// </summary>
public sealed class GetQuoteFunction
{
    private const string ApiKeyHeaderName = "x-api-key";
    private const string SymbolQueryParamName = "symbol";

    private readonly IQuoteService _quoteService;
    private readonly RateLimitPolicy _rateLimitPolicy;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<GetQuoteFunction> _logger;

    public GetQuoteFunction(
        IQuoteService quoteService,
        RateLimitPolicy rateLimitPolicy,
        TimeProvider timeProvider,
        ILogger<GetQuoteFunction> logger)
    {
        _quoteService = quoteService;
        _rateLimitPolicy = rateLimitPolicy;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    [Function("GetQuote")]
    public IActionResult Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "quotes")] HttpRequest request)
    {
        var apiKey = request.Headers[ApiKeyHeaderName].FirstOrDefault();
        var decision = _rateLimitPolicy.Evaluate(apiKey, _timeProvider.GetUtcNow());

        if (!decision.IsAllowed)
        {
            return BuildTooManyRequestsResult(request, decision);
        }

        var symbol = request.Query[SymbolQueryParamName].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(symbol))
        {
            return new BadRequestObjectResult(new { error = $"Query parameter '{SymbolQueryParamName}' is required." });
        }

        var quote = _quoteService.GetQuote(symbol);
        return new OkObjectResult(quote);
    }

    private IActionResult BuildTooManyRequestsResult(HttpRequest request, RateLimitDecision decision)
    {
        _logger.LogWarning(
            "Rate limit exceeded for tier {Tier}: {RequestCount}/{MaxRequests} requests in window",
            decision.Tier, decision.RequestCountInWindow, decision.MaxRequestsPerWindow);

        var retryAfterSeconds = (int)Math.Ceiling(decision.RetryAfter?.TotalSeconds ?? 0);
        request.HttpContext.Response.Headers.RetryAfter = retryAfterSeconds.ToString();

        var problemDetails = RateLimitProblemDetails.FromDecision(decision);

        return new ObjectResult(problemDetails)
        {
            StatusCode = (int)HttpStatusCode.TooManyRequests,
            ContentTypes = { "application/problem+json" }
        };
    }
}
