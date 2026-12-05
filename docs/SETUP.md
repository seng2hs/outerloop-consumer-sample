# Outer Loop consumer sample — setup

<<<<<<< Updated upstream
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
=======
Repo: https://github.com/seng2hs/outerloop-consumer-sample

## Repo settings (once)

1. Optional Actions **variable**:
   - `PRONATIVE_REVIEW_URL` — default `https://dev-api.procodereview.pronative.ai`
2. **Do not** add on this repo:
   - `AZURE_FOUNDRY_*`, `ANTHROPIC_API_KEY`
   - `OTEL_TRACES_ENDPOINT`, `OTEL_AUTH_HEADER`
   - Gateway / App Configuration secrets  

Decision-1 + OTEL run inside **procodereview-ag**.

## How to test

1. Ensure Dev agent is healthy:  
   `curl https://dev-api.procodereview.pronative.ai/health`
2. Create a GitHub issue with acceptance criteria
3. Branch → small change → open PR with `Closes #N` in the body
4. Watch workflows:
   - **Agentic Outer Loop** — size + `make`-style gates + agent `critic-eval`
   - **CI — Trigger ProCodeReview Agent** — PR review comment via agent
   - **CodeQL** — `Analyze (csharp)`

`ai-assisted` label / provenance gates can be tuned later; critic-eval and code-review call the agent on every non-draft PR.
>>>>>>> Stashed changes
