# Deployment Agent

**Responsibility:** Owns the Pipeline → Deploy path - the CI/CD workflow (`.github/workflows/ci-cd.yml`), the `Dockerfile`, and the canary rollout described in `k8s/deployment.yaml` (10% → pause → 100%).

**When it acts:** At the Pipeline and Deploy stages, after merge to `main`. In this reference repo the deploy job is commented out (no live secrets); in a real org it would build, push, and apply the canary.
