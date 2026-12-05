# Outer Loop consumer sample

**Fork/template-style** .NET 10 repo used to test:

1. **Outer Loop** (`agentic-outer-loop-eval.yml`, merge telemetry, CodeQL) — Practice Groups 11–18 / Decision-1  
2. **ProCodeReview agent call** (`ci-code-review.yml`) — POSTs to `procodereview-ag`

This is **not** the product agent. The agent lives in `procodereview-ag`.

## Suggested GitHub name

`outerloop-consumer-sample`

Local folder: `D:\Work\ProNative\outerloop-consumer-sample`

## Quick start

```bash
make check
```

Open a small PR against an issue (`Closes #N`). See [docs/SETUP.md](docs/SETUP.md).

## What runs on a PR

| Workflow | Purpose |
| :--- | :--- |
| `agentic-outer-loop-eval.yml` | Size → CI/coverage/gitleaks → Decision-1 via **company agent API** (no gateway secrets here) → Langfuse span |
| `codeql.yml` | `Analyze (csharp)` |
| `outer-loop-merge-telemetry.yml` | Lifecycle span on PR close/merge |
| `ci-code-review.yml` | Calls ProCodeReview HTTP API (student: `enable_critic: false`) |

## Sample domain

`Cart` + unit tests — intentionally small so blast-radius gates stay green while you experiment.
