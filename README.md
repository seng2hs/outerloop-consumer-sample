# Outer Loop consumer sample

**.NET 10** sample that exercises Outer Loop gates and the **ProCodeReview** product agent.  
This repo does **not** hold gateway / Foundry / OTEL secrets.

Agent service: `procodereview-ag`

| Environment | Base URL |
| --- | --- |
| Dev | `https://dev-api.procodereview.pronative.ai` |
| PG2 (training) | `https://pg2-api.procodereview.pronative.live` |

## Local

```bash
make check
```

## What runs on a PR

| Workflow | Purpose |
| :--- | :--- |
| `agentic-outer-loop-eval.yml` | Size → build/tests → **agent** `POST /api/outer-loop/critic-eval` |
| `ci-code-review.yml` | **agent** `POST /api/code-review/review/github` |
| `codeql.yml` | `Analyze (csharp)` |

Learner / training repos must set Actions variable `PRONATIVE_REVIEW_URL` to `https://pg2-api.procodereview.pronative.live`.  
Langfuse/OTEL runs **inside** `procodereview-ag`, not in this repo.

See [docs/SETUP.md](docs/SETUP.md).

## Sample domain

`Cart` + unit tests — kept small so blast-radius gates stay green.
