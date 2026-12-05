# Outer Loop consumer sample — setup

Repo: https://github.com/seng2hs/outerloop-consumer-sample  
Local: `D:\Work\Senthil\outerloop-consumer-sample`

## End-user model (no company secrets)

Consumers / students **never** get Foundry or LLM gateway keys.

| Need | Where it lives |
| --- | --- |
| Decision-1 + remediation | Company agent `POST /api/outer-loop/critic-eval` |
| PR code review comments | Company agent `POST /api/code-review/review/github` |
| Consumer Actions | Only `GITHUB_TOKEN` + optional `PRONATIVE_REVIEW_URL` |

## Repo settings (once)

1. Label `ai-assisted` (already created)
2. Optional Actions **variable** (not a secret):
   - `PRONATIVE_REVIEW_URL` — default `https://dev-api.procodereview.pronative.ai`
3. Optional (company-only / skippable):
   - `OTEL_*` for Langfuse from this repo (Job 4 skips if unset)
   - `GITLEAKS_LICENSE` on org-owned repos

## How to test

1. Create issue with acceptance criteria  
2. Branch → small change → PR with `Closes #N` and `ai-assisted`  
3. Watch Outer Loop Jobs 1–4, CodeQL, and `CI — Trigger ProCodeReview Agent`

Until Dev agent deploy is healthy, Job 3 critic and the review curl may `SKIPPED` / fail soft — deterministic gates still run.
