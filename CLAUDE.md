# CLAUDE.md

Conventions for working in this repo, human or agent. This repo is the reference implementation behind the [Agentic SDLC Studio](https://agentic-sdlc-studio-o685u.azurewebsites.net/) showcase.

## Build & test

```bash
dotnet build -c Release                      # build the solution
dotnet test -c Release                       # run all unit tests
dotnet format --verify-no-changes            # check formatting (CI enforces this)
```

To run the function locally (requires [Azure Functions Core Tools](https://learn.microsoft.com/azure/azure-functions/functions-run-local) - only needed to *run*, not to build/test):

```bash
cd src/GetQuote
func start
```

## Where things live

| Concern | Location |
|---|---|
| Function entry point + DI wiring | `src/GetQuote/Program.cs` |
| HTTP trigger | `src/GetQuote/Functions/GetQuoteFunction.cs` |
| Rate-limit decision logic (host-independent, unit-testable) | `src/GetQuote/RateLimiting/` |
| Quote lookup | `src/GetQuote/Quotes/` |
| Unit tests | `tests/GetQuote.Tests/` |
| CI/CD | `.github/workflows/ci-cd.yml` |
| Container build | `Dockerfile` |
| Kubernetes manifests + canary intent | `k8s/` |
| Agent cast role definitions | `.claude/agents/` |
| Lifecycle-stage-to-repo mapping | `docs/golden-path.md` |

## Conventions

- Keep business logic (tier resolution, limit checks) in plain classes under `RateLimiting/` - no Functions host or HTTP types in that layer, so it stays unit-testable without spinning up the Functions runtime.
- The Function handler (`GetQuoteFunction.Run`) stays thin: parse the request, delegate to `RateLimitPolicy`, map the decision to an HTTP result.
- Unknown or missing API keys must fail closed to the `Free` tier - never fail open.
- `local.settings.json` holds demo-only values (no real secrets) so the repo is runnable out of the box. Never put real keys or connection strings in it.

## Human-approves-merges

Agents (Planning, Implementation, QA, Code-review, Security-review, Deployment, Observability - see `.claude/agents/`) can propose and review changes, but a human approves every merge to `main`. CI must be green (build, test, format) before a human reviews; CI passing is necessary, not sufficient.
