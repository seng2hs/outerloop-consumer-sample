# Outer Loop consumer sample — setup

## Suggested GitHub repo name

`outerloop-consumer-sample` (under your org or personal account)

## After you create the empty repo

```bash
cd D:\Work\ProNative\outerloop-consumer-sample
git init
git add .
git commit -m "Initial Outer Loop consumer sample."
git branch -M main
git remote add origin https://github.com/<you>/outerloop-consumer-sample.git
git push -u origin main
```

Or tell the agent the repo URL and it can push for you.

## Repo settings (once)

1. Create label `ai-assisted`
2. Optional Actions secrets for full Outer Loop Job 3/4:
   - `AZURE_FOUNDRY_ENDPOINT`, `AZURE_FOUNDRY_KEY`
   - `ANTHROPIC_API_KEY` (remediation on FAIL)
   - `OTEL_TRACES_ENDPOINT`, `OTEL_AUTH_HEADER`
   - `GITLEAKS_LICENSE` (org repos)
3. Optional Actions variable:
   - `PRONATIVE_REVIEW_URL` — default `https://dev-api.procodereview.pronative.ai` (or `http://host.docker.internal:5037` is not reachable from GitHub-hosted runners; for local agent testing call curl yourself)

## How to test

1. Create issue with acceptance criteria
2. Branch → small change → PR with `Closes #N` and `ai-assisted` label
3. Watch:
   - Outer Loop Jobs 1–4
   - CodeQL
   - `CI — Trigger ProCodeReview Agent` (needs deployed agent URL or will fail curl until Dev is up)
