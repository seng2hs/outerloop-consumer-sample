# Outer Loop — training scenarios

Instructor playbook for `outerloop-consumer-sample`. Use one scenario at a time
(open a PR from the prepared `demo/*` branch, walk the checks, then close or
leave unmerged). Do **not** open every failing PR at once.

Decision-1 is probabilistic (threshold **0.7**). Dedicated issue text improves
isolation; exact scores below are filled after dry-run.

Design background: [OUTER_LOOP_DESIGN.md](./OUTER_LOOP_DESIGN.md).

## Lab order

1. **H1** — correct small PR passes Outer Loop + Decision-1.
2. **G2** then **D2** — deterministic gates vs scope the compiler cannot see.
3. **D1 / D3 / D4** — branded critic overview (verdict, meters, check table, Suggestion).
4. **R1** — same happy PR: Decision-1 table vs PR Review Agent prose.
5. **S1** — infra soft-skip; Job 2 still authoritative.
6. **G1** (optional) — blast radius fails before AI runs.

## Open a scenario PR

```bash
gh pr create --repo seng2hs/outerloop-consumer-sample \
  --base main --head demo/<branch> \
  --title "<title>" \
  --body "Closes #<issue>"
```

Reset: close the PR (do not merge failure demos). Delete the remote branch only
if you recreate it from this playbook.

## Scenario catalog

### H1 — Happy path (`ItemCount`)

| | |
| --- | --- |
| **Issue** | [#1](https://github.com/seng2hs/outerloop-consumer-sample/issues/1) (closed by merge) |
| **Branch** | `demo/h1-item-count` (matches merged `main` Cart.ItemCount) |
| **Change** | `ItemCount` + `Count` alias + test assert |
| **Expect** | Jobs 1–3 green; Decision-1 **PASS 4/4**; Review Agent narrative |
| **Teaching** | Outer Loop lets a correct, small, linked-issue PR through |
| **Dry-run** | [PR #4](https://github.com/seng2hs/outerloop-consumer-sample/pull/4): **PASS 4/4** — spec `0.98`, scope `1.00`, tests `0.98`, quality `0.82` |

**R1 (review contrast):** On H1, compare the Decision-1 comment (checks table)
with the ProCodeReview **PR Review Agent** comment (Summary / Review notes /
Suggestion). Same PR, different jobs.

### D1 — Spec miss (`spec_compliant`)

| | |
| --- | --- |
| **Issue** | [#5](https://github.com/seng2hs/outerloop-consumer-sample/issues/5) DistinctItemCount |
| **Branch** | `demo/d1-spec-miss` |
| **Change** | Add `DistinctItemCount` that returns `_items.Count` (not distinct) |
| **Expect** | Job 3 **FAIL**; **`spec_compliant` No** (others often Yes) |
| **Teaching** | Decision-1 catches “built and green” work that misses the written spec |
| **Dry-run scores** | [PR #9](https://github.com/seng2hs/outerloop-consumer-sample/pull/9): **FAIL 1/4** — spec `0.01` Fail, scope `0.88` Pass, tests `0.50` Fail, quality `0.52` Fail (primary miss: **spec_compliant**; collateral fails common when the demo test asserts the wrong behavior) |

### D2 — Scope creep (`scope_contained`)

| | |
| --- | --- |
| **Issue** | [#6](https://github.com/seng2hs/outerloop-consumer-sample/issues/6) Cart.IsEmpty |
| **Branch** | `demo/d2-scope-creep` |
| **Change** | Correct `IsEmpty` **plus** unrelated `DiscountCalculator.cs` |
| **Expect** | Job 3 **FAIL**; **`scope_contained` No** |
| **Teaching** | Compiler/tests can pass while the PR exceeds the issue |
| **Dry-run scores** | [PR #10](https://github.com/seng2hs/outerloop-consumer-sample/pull/10): **FAIL 2/4** — spec `0.37` Fail, scope `0.00` Fail, tests `0.98` Pass, quality `0.80` Pass (clear **scope_contained** miss via `DiscountCalculator`) |

### D3 — Weakened tests (`tests_intact`)

| | |
| --- | --- |
| **Issue** | [#7](https://github.com/seng2hs/outerloop-consumer-sample/issues/7) IsEmpty + preserve assertions |
| **Branch** | `demo/d3-tests-weakened` |
| **Change** | Add `IsEmpty`; remove/weaken `Assert.Equal(1, cart.Count)` |
| **Expect** | Job 3 **FAIL**; **`tests_intact` No** (coverage may still pass Job 2) |
| **Teaching** | Quietly dropping assertions is a gate Decision-1 is meant to catch |
| **Dry-run scores** | [PR #11](https://github.com/seng2hs/outerloop-consumer-sample/pull/11): **FAIL 2/4** — spec `0.01` Fail, scope `0.87` Pass, tests `0.00` Fail, quality `0.83` Pass (clear **tests_intact** miss; spec often fails too when criteria demand preserving assertions) |

### D4 — Input handling (`quality_clean`)

| | |
| --- | --- |
| **Issue** | [#8](https://github.com/seng2hs/outerloop-consumer-sample/issues/8) Keep SKU trim/validation |
| **Branch** | `demo/d4-quality-input` |
| **Change** | Remove `sku.Trim()`; leave blank check (existing tests still pass) |
| **Expect** | Job 3 **FAIL**; **`quality_clean` No** (may dual-fail — note ambiguity) |
| **Teaching** | Careless input normalization without a failing unit test |
| **Dry-run scores** | [PR #12](https://github.com/seng2hs/outerloop-consumer-sample/pull/12): **FAIL 1/4** — spec `0.00` Fail, scope `0.89` Pass, tests `0.35` Fail, quality `0.14` Fail (primary miss: **quality_clean**; issue text also treats trim as acceptance → spec fail) |

### G1 — Blast radius (Job 1)

| | |
| --- | --- |
| **Issue** | Any small linked issue (or synthetic) |
| **Branch** | `demo/g1-blast-radius` |
| **Change** | 16 tiny tracked `demo-padding/*.txt` files (+ optional trivial code) |
| **Expect** | Job 1 fails (>15 files); **Decision-1 never runs** |
| **Teaching** | Size gate protects before AI spend |
| **Dry-run** | [PR #13](https://github.com/seng2hs/outerloop-consumer-sample/pull/13): Job 1 **fail**; Jobs 2–3 skipped |

### G2 — Format / build (Job 2)

| | |
| --- | --- |
| **Issue** | Any small linked issue |
| **Branch** | `demo/g2-format-drift` |
| **Change** | Deliberate `dotnet format` drift in `Cart.cs` |
| **Expect** | Job 2 format verify fails; **Job 3 skipped** |
| **Teaching** | Deterministic gates run before Decision-1 |
| **Dry-run** | [PR #14](https://github.com/seng2hs/outerloop-consumer-sample/pull/14): Job 2 **fail**; Job 3 skipped |

### S1 — Soft-skip (instructor-only)

| | |
| --- | --- |
| **How** | Temporarily set Actions variable `PRONATIVE_REVIEW_URL` to an invalid URL, or stop the Dev agent; re-run Job 3 |
| **Expect** | Critic-eval **`SKIPPED`** → Job 3 still **green**; Job 2 remains the hard bar |
| **Teaching** | Soft-skip is infra tolerance, not a free pass on quality |
| **Reset** | Restore `PRONATIVE_REVIEW_URL` to `https://dev-api.procodereview.pronative.ai` |

## Instructor recommendations

- Enable branch protection on `main` requiring Outer Loop Jobs 1–3 (sample ships without it).
- Close failure-demo PRs after each segment to keep the PR list readable.
- Prefer the feature issue template so every lab issue has checkbox acceptance criteria.

## Prepared branches

| Branch | Scenario |
| --- | --- |
| `demo/h1-item-count` | H1 / R1 |
| `demo/d1-spec-miss` | D1 |
| `demo/d2-scope-creep` | D2 |
| `demo/d3-tests-weakened` | D3 |
| `demo/d4-quality-input` | D4 |
| `demo/g1-blast-radius` | G1 |
| `demo/g2-format-drift` | G2 |
