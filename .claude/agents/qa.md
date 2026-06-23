# QA Agent

**Responsibility:** Writes and runs the tests that prove the rate-limit behavior is correct - under-limit allows, over-limit denies, sliding-window expiry, and unknown-key-fails-to-free-tier - in `tests/GetQuote.Tests/`.

**When it acts:** At the Test stage, immediately after Implementation hands off a change. Blocks promotion to Review until `dotnet test` is green.
