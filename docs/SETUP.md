# Outer Loop consumer sample — setup

Repo: https://github.com/seng2hs/outerloop-consumer-sample  
Local: `D:\Work\Senthil\outerloop-consumer-sample`

## End-user model (no company secrets)

Consumers / students **never** get Foundry, LLM gateway, or Langfuse/OTEL keys.

| Need | Where it lives |
| --- | --- |
| Decision-1 + remediation + Langfuse span | Company agent (`procodereview-ag`) |
| PR code review comments | Company agent |
| Consumer Actions | Only automatic `GITHUB_TOKEN` (+ optional public URL var) |

## Repo settings (once)

1. Label `ai-assisted`
2. Optional Actions **variable** (not a secret):
   - `PRONATIVE_REVIEW_URL` — default `https://dev-api.procodereview.pronative.ai`
3. Optional org-only: `GITLEAKS_LICENSE` if Gitleaks requires it on org repos

## How to test

1. Create issue with acceptance criteria  
2. Branch → small change → PR with `Closes #N` and `ai-assisted`  
3. Watch Outer Loop Jobs 1–3, CodeQL, and `CI — Trigger ProCodeReview Agent`
