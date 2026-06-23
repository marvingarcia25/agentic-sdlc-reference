using GetQuote.Quotes;
using GetQuote.RateLimiting;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();
builder.Services.AddApplicationInsightsTelemetryWorkerService();
builder.Services.ConfigureFunctionsApplicationInsights();

builder.Services.AddOptions<RateLimitOptions>()
    .Configure<IConfiguration>((options, configuration) =>
        configuration.GetSection(RateLimitOptions.SectionName).Bind(options));

builder.Services.AddSingleton<TierResolver>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();
    var apiKeyToTier = new ApiKeyTierMapOptions();
    configuration.GetSection(ApiKeyTierMapOptions.SectionName).Bind(apiKeyToTier);
    return new TierResolver(apiKeyToTier);
});

builder.Services.AddSingleton(serviceProvider =>
    serviceProvider.GetRequiredService<Microsoft.Extensions.Options.IOptions<RateLimitOptions>>().Value);

builder.Services.AddSingleton<ISlidingWindowStore, InMemorySlidingWindowStore>();
builder.Services.AddSingleton<RateLimitPolicy>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IQuoteService, SyntheticQuoteService>();

builder.Build().Run();
