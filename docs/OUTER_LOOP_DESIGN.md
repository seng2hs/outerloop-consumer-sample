# Outer Loop — detailed design

> Mirrored for consumer readers from `procodereview-ag/docs/OUTER_LOOP_DESIGN.md`.
> Agent source paths below refer to that repository; workflow paths under `.github/workflows/` are in this sample.

How the consumer Outer Loop, ProCodeReview agent, LLM gateway, and GitHub
dependencies fit together. Based on the current code in
`procodereview-ag` and `outerloop-consumer-sample`.

## 1. Split of responsibility

| Layer | Owns | Does **not** own |
| --- | --- | --- |
| **Consumer repo** (e.g. `outerloop-consumer-sample`) | PR workflows, deterministic gates, issue/diff gather, posting Decision-1 comments, interpreting PASS/FAIL/SKIPPED and completed/skipped | Gateway keys, Foundry, Key Vault, OTLP export |
| **ProCodeReview agent** (`procodereview-ag`) | Decision-1 + remediation, PR Review / Critic agents, GitHub App comment upsert (review path), App Config / MI secrets, OTEL | Outer Loop workflow YAML |
| **Pronative LLM gateway** | `/llm/v1/decisions`, `/llm/v1/chat/completions`, model routing | GitHub / PR policy |
| **GitHub** | PR events, issue text, Actions `GITHUB_TOKEN`, comment API | LLM credentials |

```mermaid
flowchart LR
  PR[GitHub PR event] --> W1[Outer Loop workflow]
  PR --> W2[Code Review workflow]
  W1 -->|POST /api/outer-loop/critic-eval| AG[ProCodeReview Api]
  W2 -->|POST /api/code-review/review/github| AG
  AG --> GW[Pronative LLM gateway]
  AG --> GH[GitHub API]
  AG --> OTEL[OTLP / Langfuse]
  W1 -->|gh pr comment| GH
```

Product CI/CD for the **agent service** lives only in `procodereview-ag`
(`.github/workflows/ci.yml`, `cd-dev.yml`, `cd-prod.yml`). Outer Loop PR-gate
workflows live only in **consumer** repos.

---

## 2. End-to-end picture on a sample PR

Two workflows run in parallel on `pull_request` (opened / synchronize /
reopened / ready_for_review):

1. **Agentic Outer Loop** — Jobs 1→2→3→4 (sequential needs).
2. **CI — Trigger ProCodeReview Agent** — single job, independent.
3. **CodeQL** — advisory in the sample (`continue-on-error` on analyze).

```mermaid
sequenceDiagram
  participant Dev as Author
  participant GH as GitHub
  participant OL as Outer Loop workflow
  participant CR as Code Review workflow
  participant API as ProCodeReview Api
  participant GW as LLM gateway

  Dev->>GH: open / push PR
  par Outer Loop
    GH->>OL: pull_request
    OL->>OL: Job1 provenance + size
    OL->>OL: Job2 build/test/format/...
    OL->>API: critic-eval (issue + diff)
    API->>GW: POST /decisions (Decision-1)
    opt FAIL
      API->>GW: chat remediation
    end
    API-->>OL: PASS|FAIL|SKIPPED + markdown
    OL->>GH: gh pr comment (critic markdown)
  and Code review
    GH->>CR: pull_request (skip drafts)
    CR->>API: review/github
    API->>GH: fetch PR via caller token
    API->>GW: chat Review Agent
    API->>GH: upsert branded review comment
    API-->>CR: completed|skipped
  end
```

---

## 3. Outer Loop steps (consumer)

Workflow: `.github/workflows/agentic-outer-loop-eval.yml`

### Job 1 — Provenance & PR Size Gate

| Step | What | Gate? |
| --- | --- | --- |
| Detect Agent Provenance (Group 11) | Scans commit trailers for `Co-Authored-By: Claude|Copilot|Cursor|Agent` or label `ai-assisted` → `is_agent_pr` | **Informational only** (not used to fail/skip later) |
| Blast radius (Group 14) | Diff vs `origin/${base}...HEAD`, excluding bin/obj/lockfile | Fail if **>15 files** or **>600 LOC** |
| Extract linked issue | First `#[0-9]+` in PR body → `issue_number` | Soft: missing issue → synthetic “No linked issue” later |

**Depends on:** checkout with full history.  
**Outputs:** `is_agent_pr`, `issue_number`.

### Job 2 — Deterministic Validation Gates

Requires Job 1 success.

| Step | Gate strength |
| --- | --- |
| `dotnet restore` | Hard fail |
| Dependency review (`high`, deny GPL/AGPL) | **Advisory** (`continue-on-error`) |
| `dotnet list … --vulnerable` | Runs; no explicit fail parse |
| `dotnet format --verify-no-changes` | Hard fail |
| Release build `-warnaserror` | Hard fail |
| Tests: **80% line** then **75% branch** coverage | Hard fail |
| Gitleaks | **Advisory** (`continue-on-error`) |

**Depends on:** Job 1, .NET from `global.json`, NuGet feed availability.

### Job 3 — AI Critic Review (Spec vs Diff)

Requires Jobs 1 and 2.

1. Load issue title/body via `gh issue view` (or synthetic empty criteria).
2. Build `pr.diff` (same pathspecs as blast-radius exclude).
3. Truncate diff client-side to **100_000** chars.
4. `POST ${PRONATIVE_REVIEW_URL}/api/outer-loop/critic-eval` with bearer `GITHUB_TOKEN`.
5. Read `verdict`, `spec_score`, `comment_markdown`.
6. **Consumer** posts markdown with `gh pr comment` (new comment each run; no upsert).
7. Exit:
   - `PASS` → green  
   - `SKIPPED` → green (infra soft-skip)  
   - `FAIL` / anything else → **fails Job 3**

**Depends on:** Dev agent URL + healthy Decision-1 path; issue readable by Actions token.

### Job 4 — Telemetry note

`if: always()` after Jobs 1–3. Consumer only logs; real OTEL is on the agent.

---

## 4. Parallel: PR Code Review trigger

Workflow: `.github/workflows/ci-code-review.yml`

- Skips **draft** PRs.
- No checkout — agent fetches the PR.
- Body: `{ repository, pull_request_number, commit_sha, enable_critic: false }`.
- Accepts HTTP 200 with `agent_report.status` ∈ `{ completed, skipped }`.
- Soft-skip keeps consumer green when gateway/review models are unavailable.

This is **not** Decision-1. It is the branded **PR Review Agent** comment path
(`<!-- pronative-ai-pr-review-agent -->`), optionally Critic Agent when
`enable_critic` / `Review:EnableCritic` is true.

---

## 5. Agent endpoints

### 5.1 `POST /api/outer-loop/critic-eval`

| | |
| --- | --- |
| Auth | Non-empty `Authorization: Bearer …` (presence only; not validated as GitHub) |
| Input | `issue_title`, `issue_body`, `diff`, optional `repository` / `pull_request_number` |
| Service | `OuterLoopCriticService.EvaluateAsync` |
| Comment author | **Consumer workflow** (`github-actions[bot]`) |
| Telemetry | Agent emits critic-eval span |

Decision-1 checks (all must be Yes for PASS):

| Key | Question (summary) |
| --- | --- |
| `spec_compliant` | Diff satisfies issue acceptance criteria? |
| `scope_contained` | Changes limited to relevant files / no unrequested deps? |
| `tests_intact` | Existing assertions preserved (no weaken/skip)? |
| `quality_clean` | Config / inputs handled carefully? |

Scoring:

- Gateway: `POST {AzureOpenAI:Endpoint}/decisions` (noul), model id **`Decision-1`**.
- Probability ≥ **`OuterLoop:DecisionThreshold`** (default **0.7**) → Yes.
- `spec_score` = count of Yes (0–4).
- Verdict: **PASS** only at 4/4; else **FAIL**.
- On FAIL → chat remediation (`RemediationModel`, default `gpt-5.4-mini`, backup `gpt-5.4-nano`).
- Truncation inside service: Decision state diff **30k**; remediation diff **8k**.

`SKIPPED` when gateway unconfigured or Decision-1 call throws — consumer stays green.

### 5.2 `POST /api/code-review/review/github`

| | |
| --- | --- |
| Auth | Bearer used for GitHub PR fetch; App token preferred for comment upsert |
| Orchestrator | `CodeReviewOrchestrator` |
| Comment author | GitHub App bot if installed, else caller token |
| Soft skip | Draft skip, missing gateway, review pipeline exception → HTTP **200** `skipped` |
| Hard fail | 400 validation, 401/404 GitHub, unexpected 500 |

Flow: resolve critic flag → App auth → fetch PR/files/patch (max diff chars) →
ReviewAgentService (`/chat/completions`) → optional CriticAgentService →
format + upsert marker comments → `completed`.

---

## 6. Dependency flow (credentials & config)

```mermaid
flowchart TB
  subgraph Consumer
    GHT[GITHUB_TOKEN]
    URL[PRONATIVE_REVIEW_URL]
  end

  subgraph Agent_host["Agent host / AKS"]
    MI[Workload identity MI]
    AC[Azure App Configuration<br/>prefix procodereview:]
    KV[Key Vault refs]
    API[Api + Agent + GitHub projects]
  end

  subgraph External
    GW[Gateway /llm/v1]
    GHAPI[GitHub API]
    OTLP[OTLP endpoint]
  end

  GHT -->|Bearer on both POSTs| API
  URL --> API
  MI --> AC
  AC --> KV
  AC -->|AzureOpenAI Endpoint ApiKey or TokenScope| API
  AC -->|GitHub AppId PrivateKey| API
  AC -->|OuterLoop Decision* Threshold RemediationModel| API
  AC -->|Telemetry OTLP| API
  API -->|ApiKey Bearer preferred else MI token| GW
  API -->|caller token fetch; App token comments| GHAPI
  API --> OTLP
```

### Auth precedence (LLM)

1. If `AzureOpenAI:ApiKey` set → `Authorization: Bearer <ApiKey>`.
2. Else if `AzureOpenAI:TokenScope` set → MI client assertion for that scope.
3. Gateway “configured” only when Endpoint + one of the above exist.

### Routes

| Use | Method |
| --- | --- |
| Decision-1 | `POST …/llm/v1/decisions` |
| Review / Critic / remediation | `POST …/llm/v1/chat/completions` |

### Defaults (product)

| Setting | Default |
| --- | --- |
| Decision model / name | `Decision-1` |
| Decision threshold | `0.7` |
| Remediation | `gpt-5.4-mini` (backup `gpt-5.4-nano`) |
| Review | `gpt-5.4-mini` (backup `gpt-5.4-nano`) |
| Critic (full review) | `DeepSeek-V4-Pro` (backup `DeepSeek-V3`) |
| Gateway base (dev) | `https://dev-gateway.pronative.ai/llm/v1` |
| Agent API (dev) | `https://dev-api.procodereview.pronative.ai` |
| Agent API (PG2 / training) | `https://pg2-api.procodereview.pronative.live` |

Gateway / Foundry / KV secrets stay **only** on the agent service.

---

## 7. Critic-eval data path (detailed)

```text
PR body "Closes #1"
        │
        ▼
Job1 extracts issue_number=1
        │
        ▼
Job3: gh issue view → title + acceptance criteria
      git diff base...HEAD → pr.diff
        │
        ▼
POST /api/outer-loop/critic-eval
  { issue_title, issue_body, diff, repository, pull_request_number }
        │
        ▼
OuterLoopCriticService
  state = Issue + truncated diff
  DecideAsync(Decision-1, 4 noul questions)
        │
        ├─ each p >= 0.7 → Yes (p)
        ├─ yesCount == 4 → PASS else FAIL
        └─ FAIL → remediation chat (optional soft text if chat fails)
        │
        ▼
OuterLoopCommentFormatter → branded markdown
        │
        ▼
HTTP 200 { verdict, spec_score, checks, remediation, comment_markdown, models }
        │
        ▼
Consumer: gh pr comment --body-file …
Job3 exit code from verdict (PASS/SKIPPED ok, FAIL fails)
```

**Important:** Decision-1 markdown is posted by the **consumer**, not upserted by
the GitHub project. Full PR Review comments **are** upserted by the agent
(GitHub App / marker).

---

## 8. Contracts cheat sheet

| Surface | Success | Soft infra | Hard fail |
| --- | --- | --- | --- |
| Critic-eval verdict | `PASS` | `SKIPPED` (workflow green) | `FAIL` (Job 3 red) |
| Review status | `completed` | `skipped` (workflow green) | non-200 or other status |
| Case | Uppercase verdicts | Lowercase review status | — |

Remediation chat failure alone does **not** become SKIPPED; Decision-1 FAIL still fails the job.

---

## 9. Module boundaries (agent solution)

```text
Api        → HTTP, DI, orchestration, App Config bootstrap, OTEL register
Agent      → prompts, Decision-1, gateway client, Outer Loop comment format, telemetry spans
GitHub     → App JWT/install token, PR fetch, Review/Critic comment format + upsert
tests/*    → parsers, formatters, auth helpers
```

Rules:

- No Octokit in Agent.
- No LLM prompts / gateway calls in GitHub.
- Api wires only; domain stays in Agent/GitHub.

Key files:

| Concern | Path |
| --- | --- |
| Critic-eval endpoint | `src/ProNative.ProCodeReview.Api/Program.cs` |
| Review orchestration | `src/…Api/Services/CodeReviewOrchestrator.cs` |
| Decision-1 service | `src/…Agent/Services/OuterLoopCriticService.cs` |
| Critic comment brand | `src/…Agent/Services/OuterLoopCommentFormatter.cs` |
| Gateway + DecideAsync | `src/…Agent/Services/PronativeGatewayChatClient.cs` |
| Token handler | `src/…Agent/Gateway/GatewayTokenHandler.cs` |
| Outer Loop options | `src/…Agent/Configuration/OuterLoopOptions.cs` |
| Review comment brand | `src/…GitHub/Services/ReviewCommentFormatter.cs` |
| Consumer Outer Loop | `outerloop-consumer-sample/.github/workflows/agentic-outer-loop-eval.yml` |
| Consumer review trigger | `outerloop-consumer-sample/.github/workflows/ci-code-review.yml` |

---

## 10. How the pieces fit (mental model)

1. **Deterministic gates prove the change is buildable, tested, and small.**  
   AI never replaces Job 2.
2. **Decision-1 asks four scoped yes/no questions against the linked issue + diff.**  
   It is a **spec gate**, not a prose review.
3. **PR Review Agent** is a separate, parallel product: narrative summary / notes /
   suggestions on the PR, optionally judged by Critic Agent.
4. **Credentials concentrate on the agent** so student/cohort repos only need
   Actions + the public Dev/Prod agent URL.
5. **Soft-skip** keeps consumers green when LLM infra is down; **FAIL** means
   Decision-1 scored the change below threshold and must be fixed or justified.

---

## 11. Training demos

Hands-on happy path and failure variations (Decision-1 check isolation, Job 1/2
gates, soft-skip, Review Agent contrast) live in
[TRAINING_SCENARIOS.md](./TRAINING_SCENARIOS.md).

## 12. Known drift / caveats (as implemented)

- Job 1 `is_agent_pr` is computed but not consumed by later jobs.
- Consumer critic-eval always **creates** a new PR comment (history stacks).
- Sample dependency-review and Gitleaks are advisory (`continue-on-error`).
- Critic-eval bearer is not GitHub-validated on the agent; review path uses the
  token for real Octokit calls.
- Docs that claim ApiKey is ignored are stale relative to `GatewayTokenHandler`
  (ApiKey takes precedence when set).
