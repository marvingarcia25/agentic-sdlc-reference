# Agentic SDLC Reference

A real, runnable .NET 8 reference implementation of the agentic sdlc told by [**Agentic SDLC Studio**](https://agentic-sdlc-studio-o685u.azurewebsites.net/) ([source](https://github.com/marvingarcia25/agentic-sdlc-studio)): adding rate limiting to an Azure Function, end to end, through seven lifecycle stages with an agent cast assisting at each one.

This is not a slide deck. Every stage in the showcase corresponds to actual, working code in this repo - see [`docs/golden-path.md`](docs/golden-path.md) for the full mapping.

## What's here

An isolated-worker **Azure Functions (.NET 8)** app, `GetQuote`, that returns a quote for a ticker symbol and enforces a **sliding-window rate limit keyed by the `x-api-key` header**, with limits read from configuration per subscription tier (`free` / `standard` / `premium`). Callers over their limit get `429 Too Many Requests` with a `Retry-After` header and an `application/problem+json` body. An unrecognized or missing API key fails closed to the strictest (`free`) tier - it never gets more headroom than a known caller.

The throttling decision itself - tier resolution, limit lookup, allow/deny - lives in a small set of plain classes (`RateLimitPolicy`, `TierResolver`) with no dependency on the Functions host, so it's unit-tested directly without spinning up the runtime.

```
src/GetQuote/
  Functions/GetQuoteFunction.cs     HTTP trigger - thin, delegates to RateLimitPolicy
  RateLimiting/                     RateLimitPolicy, TierResolver, sliding-window store, options
  Quotes/                           quote lookup (synthetic - not the point of this reference)
tests/GetQuote.Tests/               xUnit tests for the rate-limit logic
```

## Build & test

Requires the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet build -c Release
dotnet test -c Release
```

## Run locally

Running the function (not building/testing it) requires [Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local):

```bash
cd src/GetQuote
func start
```

Then call it with a sample key from `local.settings.json` (demo values only, no real secrets):

```bash
curl -H "x-api-key: demo-standard-key" "http://localhost:7071/api/quotes?symbol=MSFT"
```

Omit the header, or send a key not in the map, to see it fall back to the `free` tier and eventually `429`.

## CI/CD

[`.github/workflows/ci-cd.yml`](.github/workflows/ci-cd.yml) builds, tests, and checks formatting on every push/PR to `main`. It includes a commented-out deploy stage showing what a production pipeline would do (container build/push, canary rollout to AKS) - intentionally disabled here since it needs registry/cluster secrets this public repo doesn't hold.

[`Dockerfile`](Dockerfile) and [`k8s/`](k8s/) show the containerized deploy target, including the canary rollout intent (10% → pause for dashboard review → 100%).

## The agent cast

Seven roles, one markdown file each in [`.claude/agents/`](.claude/agents/), mapped to the seven lifecycle stages:

| Agent | Role |
|---|---|
| **Planning** | Scopes the request into a concrete design before any code is written. |
| **Implementation** | Writes the code against the plan. |
| **QA** | Writes and runs the tests that prove the behavior. |
| **Code-review** | Checks conventions, SOLID, and readability. |
| **Security-review** | Checks for fail-open bugs and committed secrets. |
| **Deployment** | Owns the CI/CD pipeline and rollout strategy. |
| **Observability** | Defines what "healthy" looks like once it's live. |

A human approves every merge to `main` - agents propose and review, they don't merge. See [`CLAUDE.md`](CLAUDE.md) for full repo conventions.

## See also

- Live showcase: https://agentic-sdlc-studio-o685u.azurewebsites.net/
- Showcase source: https://github.com/marvingarcia25/agentic-sdlc-studio
- [`docs/golden-path.md`](docs/golden-path.md) - the stage-by-stage map from showcase to this code
