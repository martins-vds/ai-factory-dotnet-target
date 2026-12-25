# Auditor capability audit — `bookcatalog-write`

**Scope:** BookCatalog write slice #70, acceptance issue #164
**Audit as of:** `de132be1e4b9d6e81c4bcdd4c621c360684e72f3`
**Source pin:** `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
**Verdict:** gaps remain. This is the Auditor's capability report, not the orchestrator acceptance report or return. The orchestrator-owned `report.md` and acceptance return were not edited or created.

## Evidence and gate run

The source checkout was present at the pinned SHA, read-only and ignored. `check_graph_fresh.py --require source` and `graph_gate.py --side source` passed. The source graph is `source/full` at the pinned SHA.

GitHub independently reports workflow **AFS acceptance gates**, run [51846732882, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51846732882), `workflow_dispatch` on `main`, head `de132be1e4b9d6e81c4bcdd4c621c360684e72f3`, conclusion `success`. Its acceptance artifact is `afs-acceptance-de132be1e4b9d6e81c4bcdd4c621c360684e72f3-51846732882-1`, retained until **2027-01-24**. The artifact was independently checked with:

```text
python .migration/harness/tools/afs-acceptance verify .migration/runs/acceptance-51846732882-1 --commit de132be1e4b9d6e81c4bcdd4c621c360684e72f3 --run-id 51846732882 --attempt 1
AFS-RESULT gate=acceptance-evidence status=verified commit=de132be1e4b9d6e81c4bcdd4c621c360684e72f3 run_id=51846732882 attempt=1
```

The verified run reports passing runtime, harness-integrity, services, both graph gates, build, format, 82 tests and 69 spec cases (`failed=0`, `pending=0`). Full mutation is `score=0.957`, `threshold=0.8`, `killed=45`, `survived=2`, `files=7`, `base=all`. The two survivors are preserved unchanged in `mutants.md`; they change the internal `BookValidationException` message string and remove an optional `ProblemDetails.Status` initializer. The first is not returned by the API; RFC 9457 does not require the body `status` member, so neither survivor establishes a confirmed observable contract violation.

The dispatcher separately supplied this spec-mutation result:

```text
--spec has no C# runner yet; 7 C# files left out;
AFS-RESULT gate=spec-mutation score=n/a reason=no-runner-for-language files=7 base=all
```

This is not part of the verified acceptance artifact. **No spec-mutation score or coverage is claimed.** The unsupported C# runner is an evidence limitation, not proof that the corresponding cases pass mutation analysis.

Durable copies are `.migration/evidence/acceptance-runs/51846732882-1.json`, `.migration/evidence/runs/acceptance-bookcatalog-write-70.md`, and `.migration/evidence/bookcatalog-write/mutants.md`. The downloaded artifact and raw logs remain in the session's gitignored `.migration/runs/acceptance-51846732882-1/` for review until artifact retention expires.

## Flows and ruling comparison

The source domain graph identifies Add Book, Edit Book and Remove Book flows. The pinned source read gate at `BooksController.cs:63-108` confirms Edit reloads by posted id, copies editable fields and saves; Delete removes and saves a matching row, then redirects. The characterization report records the legacy HTML, redirects, validation messages and missing-delete behavior. Those observations are not treated as JSON observations.

The accepted target graph is the workflow-built graph for the exact audit commit, not the checked-out target graph (which is stale for the working tree). `result.json` and the graph artifact's `SNAPSHOT.txt` identify commit `de132be1e4b9d6e81c4bcdd4c621c360684e72f3`; every fetched graph file hash matched the verified result. Its graph gate has 5 owned entry points, 0 unowned, and 5/5 reaching data. Graph queries of `CreateAsync`, `UpdateAsync` and `DeleteAsync` confirm calls into `BookMutations`; update and delete each reach the `Book` table through both `reads_from` and `writes_to`. The displayed PUT/DELETE paths take the shorter read edge, so those lines alone do not indicate missing writes. The corresponding source methods also carry read and write edges. No semantic graph/code inconsistency was found. The local graph-query header prints `built at ?` for the fetched target artifact, but its hash-verified snapshot and acceptance result both identify the exact commit above.

At the target boundary, `BooksCreateFunctions` maps POST to `CreateAsync` and a `CreatedResult` with `/api/books/{id}`; `BooksEditDeleteFunctions` maps PUT to `UpdateAsync` and 200/404, and DELETE to `DeleteAsync` and 204/404. The three customer specs assert these HTTP outcomes, validation messages, omitted/null/default fields, ignored client-managed fields, and persisted state; the passing acceptance spec run exercises them end to end. `BookMutationsTests` and endpoint tests additionally check real SQL persistence, generated identity/date, edit preservation and deletion. The API implementation and specs follow approved rulings #89, #20, #75 and the JSON representation from #23. Ruling #90 concerns read-list recorder drift and does not change this write slice.

Ruling #91 specifies Function-key protection and no exception details. The target functions declare `AuthorizationLevel.Function`; unit tests inspect the trigger metadata. However, the customer specs and `BooksHttpTests` do not send an unauthenticated write request to the actual Functions host. The host-level refusal and response body therefore remain unproved; see gap ticket #165 below. This finding is about missing end-to-end evidence, not a finding that the authorization attributes are absent.

## Ledger coverage — all 10 slice entries

| Ledger entry | Target/evidence checked | Auditor result |
|---|---|---|
| `books.create` | `BooksCreateFunctions` + `BookMutations`; create spec, endpoint tests and passing run | Migrated behavior is connected and evidenced; host-key boundary remains untested (#165). |
| `books.edit` | `BooksEditDeleteFunctions`; edit spec, endpoint tests and passing run | Migrated behavior is connected and evidenced; host-key boundary remains untested (#165). |
| `books.delete` | `BooksEditDeleteFunctions`; delete spec, endpoint tests and passing run | Migrated behavior is connected and evidenced; host-key boundary remains untested (#165). |
| `catalog.book-mutations` | `BookMutations` + `BookCatalogDbContext`; persistence/validation tests and passing run | Data mutation path connects to `Book`; evidence passes. |
| `books.create.get` | Characterization exists; no target component; ledger still `pending` | Ruling #89 explicitly defers write GET forms/screens, but the ledger disposition remains unreconciled (#166). |
| `books.edit.get` | Characterization exists; no target component; ledger still `pending` | Same approved UI deferral, unreconciled in ledger (#166). |
| `books.delete.get` | Characterization exists; no target component; ledger still `pending` | Same approved UI deferral, unreconciled in ledger (#166). |
| `books.create.screen` | Characterization exists; no target component; ledger still `pending` | Same approved UI deferral, unreconciled in ledger (#166). |
| `books.edit.screen` | Characterization exists; no target component; ledger still `pending` | Same approved UI deferral, unreconciled in ledger (#166). |
| `books.delete.screen` | Characterization exists; no target component; ledger still `pending` | Same approved UI deferral, unreconciled in ledger (#166). |

The six UI/form entries are not being reported as a demand to implement screens in this slice: #89 says they are deferred as UI. The ledger records only the old #15 initial-read scope approval and leaves each entry `pending`, rather than recording the current approved disposition. Ticket #166 requests ledger reconciliation; no ledger file was changed in this audit.

## Gaps and acceptance boundary

1. **Untested host authorization:** #165 asks for real-host tests of unauthenticated POST, PUT and DELETE under ruling #91. Applies to `books.create`, `books.edit`, `books.delete`.
2. **Missing ledger disposition:** #166 asks to reconcile six pending GET-form/screen entries to the approved #89 deferral. Applies to `books.create.get`, `books.edit.get`, `books.delete.get`, `books.create.screen`, `books.edit.screen`, `books.delete.screen`. This is a ledger reconciliation gap, not an instruction to implement the deferred UI.
3. **Spec mutation limitation:** the C# spec mutation runner is unavailable and leaves seven C# files out; no spec-mutation coverage claim is made.
4. **Human comparison remains deferred:** issue [#163](https://github.com/martins-vds/ai-factory-dotnet-target/issues/163) is open, assigned to the approver and due **2027-01-01**. Its requested side-by-side comparison has not been performed by this audit. No human sign-off or complete slice acceptance is implied.

The acceptance gate run proves the recorded gates for this exact commit; it does not waive the open evidence gaps or the human check.
