# Observability Agent

**Responsibility:** Defines what "healthy" looks like once GetQuote is live - 429 rate, latency, and error-rate signals (via Application Insights, wired in `Program.cs`) that gate the canary pause/promote decision and feed back into future Planning.

**When it acts:** At the Operate stage, after deploy. Surfaces regressions that re-open the loop back to Planning or Implementation.
