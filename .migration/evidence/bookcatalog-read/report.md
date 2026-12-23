# Slice bookcatalog-read — acceptance evidence
- Tickets: #34 (BCR-101), #35 (BCR-102) · Commit: `ad9fed6da4c4d5d89ce48d1771d90014abf26f6b` · Date: 2026-12-23

## Gates

| Gate | Command / evidence | Exit | Notes |
|---|---|---:|---|
| Acceptance artifact | [Actions run 51457112868, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51457112868); `afs-acceptance verify` against the artifact, commit and attempt | 0 | Run conclusion `success`; artifact verified for this exact commit. Artifact `afs-acceptance-ad9fed6da4c4d5d89ce48d1771d90014abf26f6b-51457112868-1`; retained through 2027-01-22. Machine result: `.migration/evidence/acceptance-runs/51457112868-1.json`. |
| Runtime, harness integrity, services, source and target graphs | Acceptance run | 0 | All passed. Target graph ownership: 2 entry points, 2 reaching data. |
| Build, idiom, tests | Acceptance run | 0 | 22 tests passed, 0 failed, 0 skipped. |
| Customer spec | Acceptance run | 0 | 7 cases, 0 failed, 0 pending. |
| CRAP | Acceptance run | 0 | Profile threshold 30. |
| Full mutation | Acceptance run | 0 | Score 1.000, threshold 0.8; 7 killed, 0 survived, 4 files. Full mutation artifact: `.migration/evidence/mutants/acceptance-bookcatalog-33.md`. |
| Spec mutation report | `afs-mutation --all --spec` through afs-run | 0 | `spec_mutation_score: n/a: no C# runner for spec mutation`; tool reported 4 C# files left out. This is report-only, not a gate or numeric score. See `.migration/evidence/runs/acceptance-bookcatalog-33.md`. |
| Ticket reconciliation | `reconcile_epic.py --repo martins-vds/ai-factory-dotnet-target --epic 33`; `ticket_guard.py --repo martins-vds/ai-factory-dotnet-target --reconcile-epic 33` | 1 / 1 | Generated and reviewed `.migration/evidence/ticket-reconciliation/33.yaml`. The committed guard verifies BCR-102 and fails only BCR-101: its Characterizer return records seven cases with `passing: n/a`; the later 7/7 spec pass is in PR #44, a different commit, so the stacked-spec same-commit proof is unavailable. Operator review required. |

## Characterization (tier A)

The six legacy exchanges were recorded by the Windows workflow from the pinned source and merged by PR #30. The acceptance artifact reports all seven target spec cases passing. The legacy recordings contain HTML; `when.replay.as` checks the recorded status and does not claim that HTML bodies or media types equal target JSON.

The JSON field names, explicit nulls, date representation, array/object shape and empty-body target 404 are from ruling #23. Title ordering follows ruling #24: SQL Server `SQL_Latin1_General_CP1_CI_AS` (case-insensitive, accent-sensitive), then ascending ID for equal titles. Target fixture IDs are explicit fixture values, not legacy identity guarantees.

The prior plan's evidence-limit paragraph is stale: it says no Windows recordings exist and describes characterization as tier C, while `.migration/characterization/bookcatalog-read.json` contains six tier-A Windows recordings and the BCR-101 return records six observations. The recorded legacy responses are HTML; they do not establish a legacy JSON contract.

## Independent audit — graph and flow review

The source graph matches pinned SHA `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`; it reports 131 nodes, 157 edges, and 15/15 entry points reaching data. The target graph was built and gated for the acceptance commit; both slice routes reach `Book` data and are owned (2/2). No graph inconsistencies were found.

The top-down review found both routes, SQL-backed query behavior, approved JSON shape, active filtering, the #24 ordering, inactive details, and 404 behavior. The authorization test checks `AuthorizationLevel.Function` metadata; live key enforcement is deferred to the deployment slice by ruling #51.

The bottom-up review found SQL Server/EF Core wiring, cold-start schema safety, and fixed test fixtures exercised by the verified remote tests. The rulings approve dropping production sample seeding (#52), startup schema initialization from this slice (#18), and legacy exception-detail disclosure (#50); the ledger records each decision with its approval.

## Mutation

Full mutation passed at 1.000 against 0.8: 7 killed, 0 survived. The spec mutation report has no numeric score because the tool reported that no C# spec runner is available and left four C# files out; no spec-mutation score is inferred.

## Capability coverage (gate 7) — independent Auditor

The initial Auditor review found four gaps across 15 ledger entries. On refresh, the Auditor dispositioned all four findings under rulings #18, #50, #51 and #52 and reported `gaps: []`. The return retains `verdict: gaps-remain` because these changed ledger inputs postdate acceptance run 51457112868; that run does not verify the updated ledger state.

| Ledger entry | Audit result |
|---|---|
| `books.list` | Covered: list spec and SQL-backed behavior tests pass, including empty-list integration coverage. |
| `books.details` | Covered: active/inactive lookup, approved JSON shape, and missing-ID cases pass. |
| `catalog.book-entity` | Read fields covered; write validation/defaults remain outside this read slice per #15. Not claimed fully migrated. |
| `catalog.routing` | Routes and function-auth metadata are present; live key enforcement is deferred to the deployment slice by #51. Other route mapping remains in progress outside BCR-102. |
| `catalog.request-data-chain` | Covered: endpoint → query → EF context → `Book` path is present and evidenced. |
| `catalog.sample-seed-data` | Production sample seeding is dropped for this slice by ruling #52; the isolated spec fixture remains test data only. |
| `catalog.localdb` | SQL Server target path exercised by the verified remote gates; no production data-migration claim. |
| `catalog.startup-wiring` | Functions host/DI wiring and no-startup-schema behavior evidenced; legacy startup remainder not claimed complete. |
| `books.list.user-agent` | Deferred for future UI under #15/#17; #23 excludes it from JSON. |
| `books.list.last-updated` | Deferred for future UI under #15/#19; #23 excludes it from JSON. |
| `books.details.screen` | Human-approved UI deferral under #15. |
| `books.shared-layout` | Human-approved UI deferral under #15. |
| `books.list.screen` | Human-approved UI deferral under #15. |
| `application.errors` | Legacy exception-detail disclosure is dropped as an approved security divergence by ruling #50. |
| `catalog.startup.schema-initialization` | Startup schema initialization is dropped from this read slice by ruling #18; production schema management belongs to a later slice. |

Count: 15 slice capabilities were checked in the initial audit; the four former findings now have approved dispositions and the refreshed return lists 0 coverage gaps. Its overall verdict remains `gaps-remain` because acceptance run 51457112868 predates the changed ledger inputs. Local SQL was unavailable to the Auditor on ARM; no local tests were run. The verified remote artifact is evidence for its gates at its recorded commit only.

## Ticket reconciliation

The epic has two closed child issues. BCR-101 is associated with PR #37 and `.migration/returns/BCR-101.afs-characterizer.yaml`; BCR-102 is associated with PR #44 and `.migration/returns/BCR-102.afs-migrator.yaml`. BCR-102 attempts #38, #40 and #42 were closed unmerged and superseded by #44. Oracle-fix issues #26, #28 and #29 relate to the earlier PR #22 characterization correction; they are outside epic #33's work-issue descendants.

The generated reconciliation retains `needs_review` for BCR-101 because the role return does not report its seven spec cases as passing, and the later Migrator pass did not land in the same commit as the Characterizer return. The ticket guard's stacked-spec evidence rule therefore cannot verify that completed disposition from the committed returns. This remains an acceptance/reconciliation issue for operator resolution; the epic is not closed.

The former audit follow-ups #50 (error handling), #51 (runtime function-key enforcement), #52 (production sample seeding), and #18 (schema initialization) have rulings recorded in their issue comments and approval-backed ledger dispositions. They are not descendants currently enumerated by the epic reconciliation.

## Assessment

**Not complete.** The exact acceptance run passed its gates for its recorded commit. The refreshed Auditor return lists 0 coverage gaps after the rulings, but retains `gaps-remain` because that run does not cover the updated ledger inputs. Reconciliation still cannot verify BCR-101 under the current return evidence. Epic #33 remains open; the human side-by-side check is still requested, and no sign-off, approval or merge is recorded.

## Human check

Requested, not completed. Compare the recorded legacy requests with target behavior:

- List: legacy `GET /Books` returned 200 HTML with six active rows in title order and omitted the inactive Matrix row. Compare those behaviors to target `GET /api/books`: 200 JSON array, active-only filtering, and the ruling's collation plus ID tie-break. The target's fixed fixture and IDs are not asserted to be legacy database values.
- Existing details: legacy active id 1 and inactive id 7 each returned 200. Compare active and inactive lookup behavior to target details for fixture IDs 101 and 106, respectively; do not equate the target fixture IDs with legacy identities.
- Missing details: recorded legacy IDs 2147483647, 0 and -1 each returned 404 HTML. Compare the target's 404 status for the mapped cases; target's empty response body is the explicit #23 ruling, not a legacy-body match.
- JSON contract: inspect target fields exactly (`id`, `title`, `author`, `isbn`, `publishedYear`, `isActive`, `createdDate`), explicit nulls, ISO 8601 date serialization with `DateTime` kind retained, and no extra fields. These target requirements come from #23; the legacy application returned HTML, not this JSON contract.
- Empty list: confirm target returns `200 []` as ruled in #23 and exercised by the SQL integration test. There is no legacy empty-list recording.
- Function-key authorization is a target-side decision from #15; verify the target function-key requirement, not a claimed legacy equivalence.

Live function-key enforcement remains a deployment-slice check under #51, not a legacy-equivalence claim. The other former audit findings are resolved by the approval-backed rulings recorded in the ledger. No human sign-off, approval or merge is recorded here.
