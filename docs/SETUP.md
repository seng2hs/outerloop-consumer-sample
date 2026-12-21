# Outer Loop consumer sample — setup

Repo: https://github.com/seng2hs/outerloop-consumer-sample

## End-user model (no company secrets)

Consumers **never** get Foundry, LLM gateway, or Langfuse/OTEL keys.

| Need | Where it lives |
| --- | --- |
| Decision-1 + remediation + Langfuse | Company agent (`procodereview-ag`) |
| PR code review comments | Company agent |
| Consumer Actions | `GITHUB_TOKEN` + optional `PRONATIVE_REVIEW_URL` |

## Repo settings (once)

1. **Required** Actions **variable** on this sample:
   - `PRONATIVE_REVIEW_URL` = `https://dev-api.procodereview.pronative.ai`
   - PG2 (`https://pg2-api.procodereview.pronative.live`) is reserved for cohort repos once its gateway auth is confirmed
2. **Required** secret `DEV_REVIEW_API_KEY` — must match the Dev agent's caller key
3. Optional org-only: `GITLEAKS_LICENSE` if required
4. **Do not** add: `AZURE_FOUNDRY_*`, `ANTHROPIC_API_KEY`, `OTEL_*`, gateway keys

```bash
gh variable set PRONATIVE_REVIEW_URL --body "https://dev-api.procodereview.pronative.ai"
```

## How to test

1. Ensure the Dev agent is healthy:  
   `curl https://dev-api.procodereview.pronative.ai/health`
2. Create a GitHub issue with acceptance criteria
3. Branch → small change → open PR with `Closes #N` in the body
4. Watch:
   - **Agentic Outer Loop** — size + CI gates + agent `critic-eval`
   - **CI — Trigger ProCodeReview Agent** — review via agent
   - **CodeQL** — `Analyze (csharp)`

`ai-assisted` label / provenance tuning can wait; critic-eval and code-review call the agent on every non-draft PR.

## Design

See [OUTER_LOOP_DESIGN.md](./OUTER_LOOP_DESIGN.md) for step-by-step Outer Loop flow, agent endpoints, and dependency diagrams.

## Training

See [TRAINING_SCENARIOS.md](./TRAINING_SCENARIOS.md) for happy-path and intentional failure demos (Decision-1 checks, Job 1/2 gates, soft-skip).
