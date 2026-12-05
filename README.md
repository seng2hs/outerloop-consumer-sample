# Outer Loop consumer sample

**.NET 10** sample that exercises Outer Loop gates and the **ProCodeReview** product agent.  
This repo does **not** hold gateway / Foundry / OTEL secrets.

Agent service: `procodereview-ag` → `https://dev-api.procodereview.pronative.ai`

## Local

```bash
make check
```

## What runs on a PR

| Workflow | Purpose |
| :--- | :--- |
<<<<<<< Updated upstream
| `agentic-outer-loop-eval.yml` | Size → CI/coverage/gitleaks → Decision-1 via **company agent API** |
| `codeql.yml` | `Analyze (csharp)` |
| `ci-code-review.yml` | Calls ProCodeReview HTTP API (student: `enable_critic: false`) |
=======
| `agentic-outer-loop-eval.yml` | Size → build/tests → **agent** `POST /api/outer-loop/critic-eval` |
| `ci-code-review.yml` | **agent** `POST /api/code-review/review/github` |
| `codeql.yml` | `Analyze (csharp)` |

Override agent URL with repo variable `PRONATIVE_REVIEW_URL` if needed.

See [docs/SETUP.md](docs/SETUP.md).
>>>>>>> Stashed changes

Langfuse/OTEL runs **inside** `procodereview-ag`, not in this repo.

## Sample domain

`Cart` + unit tests — kept small so blast-radius gates stay green.
