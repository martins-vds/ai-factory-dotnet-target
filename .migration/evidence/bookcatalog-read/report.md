# Slice bookcatalog-read — acceptance evidence
- Tickets: #34 (BCR-101), #35 (BCR-102), #57 (BCR-103) · Commit: `88920da8526a665a00fe15b74bc73b042d291607` · Date: 2026-12-24 UTC

## Gates

| Gate | Command / evidence | Exit | Notes |
|---|---|---:|---|
| Acceptance artifact | [Actions run 51492242555, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51492242555); `afs-acceptance verify` against the artifact, commit and attempt | 0 | Run conclusion `success`; artifact verified for this exact commit. Artifact `afs-acceptance-88920da8526a665a00fe15b74bc73b042d291607-51492242555-1`; expires 2027-01-23 02:38:55 UTC. Machine result: `.migration/evidence/acceptance-runs/51492242555-1.json`. |
| Runtime, harness integrity, services, source and target graphs | Acceptance run | 0 | All passed. Target graph ownership: 2 entry points, 2 reaching data. |
| Build, idiom, tests | Acceptance run | 0 | 25 tests passed, 0 failed, 0 skipped. |
| Customer spec | Acceptance run | 0 | 7 cases, 0 failed, 0 pending. |
| CRAP | Acceptance run | 0 | Profile threshold 30. |
| Full mutation | Acceptance run | 0 | Score 1.000, threshold 0.8; 7 killed, 0 survived, 4 files. Full mutation artifact: `.migration/evidence/mutants/acceptance-bookcatalog-33.md`. |
| Spec mutation report | `afs-mutation --all --spec` through afs-run | 0 | `spec_mutation_score: n/a: no C# runner for spec mutation`; tool reported 4 C# files left out. This is report-only, not a gate or numeric score. See `.migration/evidence/runs/acceptance-bookcatalog-33.md`. |
| Ticket reconciliation | `reconcile_epic.py --repo martins-vds/ai-factory-dotnet-target --epic 33`; `ticket_guard.py --repo martins-vds/ai-factory-dotnet-target --reconcile-epic 33` | 1 / 0 | The generator marked BCR-101 for review; the reviewed sequential-spec disposition cites PRs #37 and #44 and both returns. The guard passed once the reviewed reconciliation was committed. See `.migration/evidence/ticket-reconciliation/33.yaml`. |

## Characterization (tier A)

The six legacy exchanges were recorded by the Windows workflow from the pinned source and merged by PR #30. The acceptance artifact reports all seven target spec cases passing. The legacy recordings contain HTML; `when.replay.as` checks the recorded status and does not claim that HTML bodies or media types equal target JSON.

The JSON field names, explicit nulls, date representation, array/object shape and empty-body target 404 are from ruling #23. Title ordering follows ruling #24: SQL Server `SQL_Latin1_General_CP1_CI_AS` (case-insensitive, accent-sensitive), then ascending ID for equal titles. Target fixture IDs are explicit fixture values, not legacy identity guarantees.

The prior plan's evidence-limit paragraph is stale: it says no Windows recordings exist and describes characterization as tier C, while `.migration/characterization/bookcatalog-read.json` contains six tier-A Windows recordings and the BCR-101 return records six observations. The recorded legacy responses are HTML; they do not establish a legacy JSON contract.

## Independent audit — graph and flow review

The source graph matches pinned SHA `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`; it reports 131 nodes, 157 edges, and 15/15 entry points reaching data. The target graph was built and gated for the acceptance commit; both slice routes reach `Book` data and are owned (2/2). The remaining domain-flow label and route-constraint description discrepancy is tracked as known non-blocking harness issue #58; its ruling makes the knowledge graph authoritative for route existence. The actual integer constraint is confirmed by code and the real-host test. Graph alignment reported `changed=2 merged_endpoints=0`.

The top-down review found both routes, SQL-backed query behavior, approved JSON shape, active filtering, the #24 ordering, inactive details, and 404 behavior. The authorization test checks `AuthorizationLevel.Function` metadata; live key enforcement is deferred to the deployment slice by ruling #51.

The bottom-up review found SQL Server/EF Core wiring, cold-start schema safety, and fixed test fixtures exercised by the verified remote tests. The rulings approve dropping production sample seeding (#52), startup schema initialization from this slice (#18), and legacy exception-detail disclosure (#50); the ledger records each decision with its approval.

## Mutation

Full mutation passed at 1.000 against 0.8: 7 killed, 0 survived. The spec mutation report has no numeric score because the tool reported that no C# spec runner is available and left four C# files out; no spec-mutation score is inferred.

## Capability coverage (gate 7) — independent Auditor

The initial Auditor review found four gaps across 15 ledger entries; rulings #18, #50, #51 and #52 dispositioned those findings. PR #59 added real-host tests for the three later #57 findings. The refreshed independent audit verified run 51492242555, checked all 15 entries, and reported zero coverage gaps and verdict `complete`. The human check remains separate and requested.

| Ledger entry | Audit result |
|---|---|
| `books.list` | Covered: list spec and SQL-backed behavior tests pass, including empty-list integration coverage. |
| `books.details` | Active/inactive lookup, missing-ID status, and the empty 404 response body are covered; the latter is verified by BCR-103's real-host test (#57). |
| `catalog.book-entity` | Read fields covered; write validation/defaults remain outside this read slice per #15. Not claimed fully migrated. |
| `catalog.routing` | Routes, function-auth metadata and non-integer HTTP routing are covered; live key enforcement is deferred to deployment by #51. Other route mapping remains outside BCR-102. |
| `catalog.request-data-chain` | Covered: endpoint → query → EF context → `Book` path is present and evidenced. |
| `catalog.sample-seed-data` | Production sample seeding is dropped for this slice by ruling #52; the isolated spec fixture remains test data only. |
| `catalog.localdb` | SQL Server target path exercised by the verified remote gates; no production data-migration claim. |
| `catalog.startup-wiring` | Functions host/DI wiring and no-startup-schema behavior evidenced; legacy startup remainder not claimed complete. |
| `books.list.user-agent` | Deferred for future UI under #15/#17; #23 excludes it from JSON. |
| `books.list.last-updated` | Deferred for future UI under #15/#19; #23 excludes it from JSON. |
| `books.details.screen` | Human-approved UI deferral under #15. |
| `books.shared-layout` | Human-approved UI deferral under #15. |
| `books.list.screen` | Human-approved UI deferral under #15. |
| `application.errors` | Legacy exception-detail disclosure is dropped by ruling #50; BCR-103's real-host failure-path test verifies the generic 500 without exception details (#57). |
| `catalog.startup.schema-initialization` | Startup schema initialization is dropped from this read slice by ruling #18; production schema management belongs to a later slice. |

Count: 15 capabilities checked; 0 coverage gaps. Issue #58 remains a known non-blocking graph-description discrepancy. Local SQL was unavailable to the Auditor on ARM; the verified remote artifact is evidence for its gates at its recorded commit only.

## Ticket reconciliation

The reconciled epic has three closed child issues. BCR-101 is associated with PR #37 and `.migration/returns/BCR-101.afs-characterizer.yaml`; BCR-102 is associated with PR #44 and `.migration/returns/BCR-102.afs-migrator.yaml`. BCR-103 (#57) landed via PR #59 and supplies additional boundary evidence. BCR-102 attempts #38, #40 and #42 were closed unmerged and superseded by #44. Oracle-fix issues #26, #28 and #29 relate to the earlier PR #22 characterization correction; they are outside epic #33's work-issue descendants.

The generator marked BCR-101 `needs_review`. The reviewed sequential-spec disposition cites the Characterizer return in PR #37 and the later passing Migrator spec return in PR #44. After committing that disposition, the ticket guard passed for both issues.

The former audit follow-ups #50 (error handling), #51 (runtime function-key enforcement), #52 (production sample seeding), and #18 (schema initialization) have rulings recorded in their issue comments and approval-backed ledger dispositions. They are not descendants currently enumerated by the epic reconciliation.

## Assessment

**Human check passed.** The acceptance run passed; the refreshed Auditor reports zero coverage gaps. Known harness issue #58 does not block the slice under the operator ruling. Acceptance PR #64 received the approver's review on its head and merged. Epic #33 remains open pending merge of the updated reconciliation that includes BCR-103.

## Human check

Passed by the operator on PR #53: [side-by-side human check](https://github.com/martins-vds/ai-factory-dotnet-target/pull/53#issuecomment-8019394856).

The check compared the six legacy recordings with the target run on the same book data, including active filtering, CI_AS title order and Id tie-breaks, active/inactive details, and 404 responses (including the ruled empty body) for IDs `2147483647`, `0`, and `-1`. It checked the #23 JSON fields, nulls and ISO dates; the target-only `200 []` and generic 500 without exception details; and confirmed function-key enforcement remains a deployment requirement under #51. The #58 graph-label issue is acknowledged as non-blocking under its ruling. No unapproved behavior difference was found.

The human side-by-side check is complete. The approver reviewed PR #64's head and the PR merged; epic #33 remains open pending the updated reconciliation.
