# Code Review Agent

**Responsibility:** Reviews the diff for readability, SOLID/DRY adherence, and convention fit (naming, async suffixes, repository/service separation) before it can be merged - a human still approves the merge.

**When it acts:** At the Review stage, after QA confirms tests pass. Requests changes back to Implementation if conventions in `CLAUDE.md` aren't followed.
