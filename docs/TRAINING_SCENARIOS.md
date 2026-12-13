# Outer Loop — training scenarios

Instructor playbook for `outerloop-consumer-sample`. Use one scenario at a time
(open a PR from the prepared `demo/*` branch, walk the checks, then close or
leave unmerged). Do **not** open every failing PR at once.

Decision-1 is probabilistic (threshold **0.7**). Dedicated issue text improves
isolation.

Design background: [OUTER_LOOP_DESIGN.md](./OUTER_LOOP_DESIGN.md).

## Lab order

1. **Happy path** — a correct small PR passes Outer Loop + Decision-1.
2. **Formatting broken**, then **Extra unrelated code** — deterministic gates vs scope the compiler cannot see.
3. **Wrong behavior vs the issue**, **Weakened existing tests**, **Dropped input trim** — branded critic overview.
4. **Review contrast** — Decision-1 table vs PR Review Agent prose on the happy-path PR.
5. **Agent unavailable** — infra soft-skip; Job 2 still authoritative.
6. **PR too large** (optional) — blast radius fails before AI runs.

## What each scenario shows

| Scenario | What happened | What to tell the class |
| --- | --- | --- |
| **Happy path** | Outer Loop stayed green; Decision-1 agreed the PR matched the issue | "A small, focused change that matches the linked issue gets through." |
| **Wrong behavior vs the issue** | Build/tests were fine, but the code does not do what the issue asked (distinct SKU count) | "Green CI is not enough — if the behavior misses the written acceptance criteria, Decision-1 blocks merge." |
| **Extra unrelated code** | `IsEmpty` was fine, but an unrelated discount helper rode along | "The compiler won't stop scope creep. Decision-1 flags files and features the issue never asked for." |
| **Weakened existing tests** | Feature landed, but an existing Count assertion was quietly removed | "Don't weaken tests to make a change look done. Decision-1 notices missing or softened assertions." |
| **Dropped input trim** | SKU trim was removed while unit tests still passed | "Careless input handling can slip past weak tests. Decision-1 still calls out quality/input gaps." |
| **PR too large** | Job 1 stopped the PR for too many files; AI never ran | "Huge PRs fail on size first — we don't spend LLM budget until the change is small enough." |
| **Formatting broken** | Job 2 stopped on format drift; Decision-1 never ran | "Deterministic gates (format/build/tests) run before AI. Fix the basics first." |

## Open a scenario PR

```bash
gh pr create --repo seng2hs/outerloop-consumer-sample \
  --base main --head demo/<branch> \
  --title "<title>" \
  --body "Closes #<issue>

Made with [Cursor](https://cursor.com)"
```

Reset: close the PR (do not merge failure demos). Delete the remote branch only
if you recreate it from this playbook.

## Scenario catalog

### Happy path — correct `ItemCount`

| | |
| --- | --- |
| **Issue** | [#1](https://github.com/seng2hs/outerloop-consumer-sample/issues/1) (closed by merge) |
| **Branch** | `demo/h1-item-count` (matches merged `main`) |
| **Change** | `ItemCount` + `Count` alias + test assert |
| **Expect** | Jobs 1–3 green; Decision-1 full pass; Review Agent narrative |
| **Teaching** | Outer Loop lets a correct, small, linked-issue PR through |
| **What the comment means** | "This PR matches the issue, stays in scope, keeps tests honest, and handles inputs carefully — all four checklist items look good." |
| **Example PR** | [#4](https://github.com/seng2hs/outerloop-consumer-sample/pull/4) |

**Review contrast:** On this same PR, compare the Decision-1 comment (checks table)
with the ProCodeReview **PR Review Agent** comment (Summary / Review notes /
Suggestion). Same PR, different jobs.

### Wrong behavior vs the issue

| | |
| --- | --- |
| **Issue** | [#5](https://github.com/seng2hs/outerloop-consumer-sample/issues/5) DistinctItemCount |
| **Branch** | `demo/d1-spec-miss` |
| **Change** | Add `DistinctItemCount` that returns `_items.Count` (not distinct) |
| **Expect** | Job 3 red; Decision-1 says the change does not satisfy the issue |
| **Teaching** | Catches "built and green" work that misses the written spec |
| **What the comment means** | "You added a property named for distinct SKUs, but it still counts every line item — that is not what the issue asked for. Re-read the acceptance criteria and implement unique-SKU counting." |
| **Example PR** | [#9](https://github.com/seng2hs/outerloop-consumer-sample/pull/9) |

### Extra unrelated code

| | |
| --- | --- |
| **Issue** | [#6](https://github.com/seng2hs/outerloop-consumer-sample/issues/6) Cart.IsEmpty |
| **Branch** | `demo/d2-scope-creep` |
| **Change** | Correct `IsEmpty` **plus** unrelated `DiscountCalculator.cs` |
| **Expect** | Job 3 red; Decision-1 flags unrelated files/features |
| **Teaching** | Compiler/tests can pass while the PR exceeds the issue |
| **What the comment means** | "`IsEmpty` may be fine, but `DiscountCalculator` was never requested. Drop the extras and keep the PR limited to the issue." |
| **Example PR** | [#10](https://github.com/seng2hs/outerloop-consumer-sample/pull/10) |

### Weakened existing tests

| | |
| --- | --- |
| **Issue** | [#7](https://github.com/seng2hs/outerloop-consumer-sample/issues/7) IsEmpty + preserve assertions |
| **Branch** | `demo/d3-tests-weakened` |
| **Change** | Add `IsEmpty`; remove/weaken `Assert.Equal(1, cart.Count)` |
| **Expect** | Job 3 red; Decision-1 flags weakened or removed assertions |
| **Teaching** | Quietly dropping assertions is a gate Decision-1 is meant to catch |
| **What the comment means** | "You added `IsEmpty`, but you also removed the existing Count assertion. Put the old checks back and add coverage for the new behavior — don't thin the suite to land the feature." |
| **Example PR** | [#11](https://github.com/seng2hs/outerloop-consumer-sample/pull/11) |

### Dropped input trim

| | |
| --- | --- |
| **Issue** | [#8](https://github.com/seng2hs/outerloop-consumer-sample/issues/8) Keep SKU trim/validation |
| **Branch** | `demo/d4-quality-input` |
| **Change** | Remove `sku.Trim()`; leave blank check (existing tests still pass) |
| **Expect** | Job 3 red; Decision-1 flags careless input handling |
| **Teaching** | Careless input normalization without a failing unit test |
| **What the comment means** | "Blank SKUs may still throw, but trimming was removed. The issue asked to keep SKUs normalized before storage — restore trim (and keep validation) so callers don't get padded values." |
| **Example PR** | [#12](https://github.com/seng2hs/outerloop-consumer-sample/pull/12) |

### PR too large

| | |
| --- | --- |
| **Issue** | Any small linked issue (or synthetic) |
| **Branch** | `demo/g1-blast-radius` |
| **Change** | 16 tiny tracked `demo-padding/*.txt` files |
| **Expect** | Job 1 red for too many files; Decision-1 never runs |
| **Teaching** | Size gate protects before AI spend |
| **What the comment means** | "This PR is too large (>15 files). Split it before Outer Loop will even ask Decision-1." |
| **Example PR** | [#13](https://github.com/seng2hs/outerloop-consumer-sample/pull/13) |

### Formatting broken

| | |
| --- | --- |
| **Issue** | Any small linked issue |
| **Branch** | `demo/g2-format-drift` |
| **Change** | Deliberate `dotnet format` drift in `Cart.cs` |
| **Expect** | Job 2 red on format; Decision-1 never runs |
| **Teaching** | Deterministic gates run before Decision-1 |
| **What the comment means** | "Formatting/build must be clean first. Fix `dotnet format` (or build/tests), then Decision-1 can evaluate the change." |
| **Example PR** | [#14](https://github.com/seng2hs/outerloop-consumer-sample/pull/14) |

### Agent unavailable (instructor-only)

| | |
| --- | --- |
| **How** | Temporarily set Actions variable `PRONATIVE_REVIEW_URL` to an invalid URL, or stop the Dev agent; re-run Job 3 |
| **Expect** | Critic-eval skipped → Job 3 still green; Job 2 remains the hard bar |
| **Teaching** | Soft-skip is infra tolerance, not a free pass on quality |
| **What the comment means** | "The AI service could not be reached, so critic-eval was skipped. Deterministic gates still apply — fix those before relying on Decision-1." |
| **Reset** | Restore `PRONATIVE_REVIEW_URL` to `https://pg2-api.procodereview.pronative.live` (Dev: `https://dev-api.procodereview.pronative.ai`) |

## Instructor recommendations

- Enable branch protection on `main` requiring Outer Loop Jobs 1–3 (sample ships without it).
- Close failure-demo PRs after each segment to keep the PR list readable.
- Prefer the feature issue template so every lab issue has checkbox acceptance criteria.

## Prepared branches

| Branch | Scenario |
| --- | --- |
| `demo/h1-item-count` | Happy path / Review contrast |
| `demo/d1-spec-miss` | Wrong behavior vs the issue |
| `demo/d2-scope-creep` | Extra unrelated code |
| `demo/d3-tests-weakened` | Weakened existing tests |
| `demo/d4-quality-input` | Dropped input trim |
| `demo/g1-blast-radius` | PR too large |
| `demo/g2-format-drift` | Formatting broken |
