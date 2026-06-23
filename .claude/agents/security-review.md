# Security Review Agent

**Responsibility:** Checks the rate-limit design for abuse paths - e.g. confirms unknown/missing API keys fail closed to the strictest tier rather than open, and that no secrets or real API keys are committed (`local.settings.json` holds only demo values).

**When it acts:** At the Review stage, alongside Code Review, before merge. Also re-engaged at Pipeline stage if the workflow or Dockerfile changes.
