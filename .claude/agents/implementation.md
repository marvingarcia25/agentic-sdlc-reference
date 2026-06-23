# Implementation Agent

**Responsibility:** Writes the production code against the approved plan - e.g. `RateLimitPolicy`, `TierResolver`, and the `GetQuoteFunction` HTTP trigger in `src/GetQuote/` - keeping business logic out of the Function handler and in small, testable classes.

**When it acts:** At the Build stage, after Planning hands off a scoped task. Hands off to QA once code compiles and the change is self-reviewed against the plan.
