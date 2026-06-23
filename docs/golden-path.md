# Golden Path

This repo is the real, runnable embodiment of the worked example told by the [Agentic SDLC Studio](https://agentic-sdlc-studio-o685u.azurewebsites.net/) showcase: *"add rate limiting to the GetQuote Azure Function."* The showcase walks through seven lifecycle stages with an agent cast; this table maps each stage to where it actually lives here.

| Stage | What happens | Where it lives here |
|---|---|---|
| **Intake** | The request - "add rate limiting to GetQuote" - is captured as a scoped problem statement. | This README and the Planning agent's brief (see `.claude/agents/planning.md`). |
| **Plan** | Design decisions: sliding window keyed by `x-api-key`, per-tier limits from config, fail-closed to `Free` for unknown keys. | `.claude/agents/planning.md`; reflected in the shape of `src/GetQuote/RateLimiting/`. |
| **Build** | Implementation of the throttling logic and the HTTP trigger. | `src/GetQuote/RateLimiting/RateLimitPolicy.cs`, `TierResolver.cs`, `src/GetQuote/Functions/GetQuoteFunction.cs`. |
| **Test** | Unit tests proving allow/deny/window/unknown-key behavior without spinning up the Functions host. | `tests/GetQuote.Tests/`. |
| **Review** | Code review (conventions, SOLID) and security review (fail-closed behavior, no committed secrets) before a human approves the merge. | `.claude/agents/code-review.md`, `.claude/agents/security-review.md`; enforced in CI via `dotnet format --verify-no-changes`. |
| **Pipeline** | Build, test, and format checks run on every push/PR; the (disabled) deploy stage shows what a real build-and-push would do. | `.github/workflows/ci-cd.yml`. |
| **Deploy** | Containerize and roll out with a canary strategy. | `Dockerfile`, `k8s/deployment.yaml`, `k8s/service.yaml`. |
| **Operate** | Watch 429 rate, latency, and error rate to decide whether to promote the canary or roll back. | Application Insights wiring in `src/GetQuote/Program.cs`; `.claude/agents/observability.md`. |

## Agent cast

Each stage above is paired with one or more agents from the cast, defined in [`.claude/agents/`](../.claude/agents/):

- **Planning** - scopes the request into a concrete design.
- **Implementation** - writes the code.
- **QA** - writes and runs the tests.
- **Code-review** - checks conventions and readability.
- **Security-review** - checks for fail-open bugs and committed secrets.
- **Deployment** - owns the pipeline and rollout.
- **Observability** - defines what "healthy" looks like post-deploy.

A human approves every merge to `main`; agents propose and review, they do not merge.
