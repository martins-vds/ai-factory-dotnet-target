# Independent Auditor re-audit — BookCatalog write slice

- Slice: `bookcatalog-write` (#70) · Acceptance ticket: #164
- Audit commit: `2b175dd8ba4e654577a7611183a50982ee4434e3`
- Pinned source: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Acceptance run: [51942404610, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51942404610)
- Date: 2026-12-26

## A. Graph refresh

- Before other audit work, `check_graph_fresh.py --require source` passed for the pinned source and `graph_gate.py --side source` passed: 131 nodes, 157 edges, 15/15 entry points reaching data. Setup also confirmed the read-only, ignored `.source` checkout and matching `source.lock`.
- Setup and the acceptance input both pin the installed harness to `06e30e5a14af21521760cb8ff218e80a003beaec`; local runtime and migration validation passed.
- The target graph was **not rebuilt**. The GitHub acceptance run built and gated it for the audited commit. The verified artifact's `SNAPSHOT.txt`, `graph-check.md`, and `result.json` all bind it to `2b175dd8ba4e654577a7611183a50982ee4434e3`, `src` tree `ea1087c52f7535768bf1995bc1dca4210497b641`. Its graph gate passed with 92 nodes, 122 edges, 54 enriched edges, five owned endpoints and five endpoints reaching the `Book` table. Direct graph queries show the table's read/write edges for create, update and delete.
- The target graph query header rendered its build commit as `?` when querying the artifact graph through a temporary root. This is a query-display limitation, not an unverified graph: the acceptance verifier passed and the artifact snapshot, graph check and machine result identify the exact commit.
- **Known graph inconsistency (#58, still open):** target graph route labels normalize `books/{id:int}` to `books/{id}` for PUT and DELETE. The target function attributes and metadata tests preserve the integer constraint. The endpoint and data paths exist; this is a route-description discrepancy, not a missing capability.

## B. Top-down findings

- The source Create/Edit/Delete forms and GET actions are accounted for by all six UI/GET ledger entries. Each is `deferred` with approval referencing #89; the operator explicitly confirmed that disposition in #166. The target intentionally does not recreate MVC screens, form posts, redirects or antiforgery tokens as UI.
- The approved target API divergence (#89) is implemented: `POST /api/books` returns 201 with `Location` and a JSON book; `PUT /api/books/{id}` returns 200 with the book; `DELETE /api/books/{id}` returns empty 204. Missing edit/delete targets return empty 404. Validation and malformed/missing JSON return 400 problem responses with the ruled legacy field messages.
- The verified `exchanges/spec-0.json` contains the create POST followed by GET read-back and the edit POST/PUT followed by GET read-back. The observed GET responses retain all expected editable fields and the same `createdDate`; the edit ignores body ID/date and defaults omitted `isActive` to false.
- The Windows characterization records anti-forgery-free legacy POSTs returning a 500 exception page. Ruling #91 approves replacing that behavior with function-key protection, not reproducing the exception page. Ruling #20 approves the missing-delete 404 divergence from the legacy redirect; #75 preserves optional ISBN values up to 13 characters without format/checksum validation.

## C. Bottom-up findings

- Each write route is owned by a write function and reaches `BookMutations`; the verified target graph has one `Book` table node. `BooksCreateFunctions`, `BooksEditDeleteFunctions`, `BookMutations`, `Book`, the SQL Server EF Core tests and the passed customer-spec run support the end-to-end paths.
- `BookMutations.CreateAsync` validates, assigns a server identity and `DateTime.Now`, and persists. Update validates, loads the requested row and changes only editable columns; delete removes only a matching row. Unit and HTTP-boundary tests check persisted state, unchanged state on refusal, generated IDs and preservation of `CreatedDate`.
- **#165 no-key host test re-proved:** the three real Functions-host tests run with `--enableAuth` and no key. POST, PUT and DELETE return 401, expose no exception details, and leave SQL unchanged. Their auth-disabled controls on the same SQL database return the normal 201/200/204 and verify persistence. Trigger metadata separately requires `AuthorizationLevel.Function`. Per the operator's #165 ruling, these tests do not claim that a valid key was accepted; that is platform behavior.
- The local service check reported SQL Server unavailable on this ARM64 host. As an Auditor, no local application tests were substituted or rerun; the verified Actions artifact ran against the declared real services.
- Production target code has no schema create/migrate/drop or seed operation. The distinct startup-schema and sample-seed dispositions remain as human-approved in #18 and #52; test-only database creation is not presented as production seeding.

## D. Capability coverage

Ten ledger entries were checked:

| Ledger capability | Target / disposition | Evidence inspected |
|---|---|---|
| `books.create` | Migrated | Create function and mutation service; create spec/read-back; unit and no-key host tests |
| `books.edit` | Migrated | Edit function and mutation service; edit spec/read-back; unit and no-key host tests |
| `books.delete` | Migrated | Delete function and mutation service; success/missing-book spec; unit and no-key host tests |
| `catalog.book-mutations` | Migrated | EF Core `BookMutations`/`BookCatalogDbContext`; SQL Server persistence tests |
| `books.create.get` | Deferred by #89/#166 | Characterization evidence retained |
| `books.edit.get` | Deferred by #89/#166 | Characterization evidence retained |
| `books.delete.get` | Deferred by #89/#166 | Characterization evidence retained |
| `books.create.screen` | Deferred by #89/#166 | Characterization evidence retained |
| `books.edit.screen` | Deferred by #89/#166 | Characterization evidence retained |
| `books.delete.screen` | Deferred by #89/#166 | Characterization evidence retained |

Five gap classes:

- Missing: none found.
- Misplaced responsibility: none found.
- Broken flow: none found.
- Missing integration: none found.
- Untested: the required human side-by-side flow comparison is still deferred on #163 for create, edit and delete. This is the only capability-level outstanding item in this audit; #163 is open, assigned to `martins-vds`, and due 2027-01-01.

## E. Tickets created

No new capability ticket was needed. Existing follow-ups remain: #163 for the human comparison and #58 for the graph route-description discrepancy. #165 and #166 are closed with the rulings and evidence described above. No ticket, issue or PR was closed or signed off in this audit.

## F. Final gap list

| Class | Ledger entry | Ticket | Finding |
|---|---|---|---|
| Untested | `books.create` | #163 | Human comparison is deferred, not passed |
| Untested | `books.edit` | #163 | Human comparison is deferred, not passed |
| Untested | `books.delete` | #163 | Human comparison is deferred, not passed |
| Graph inconsistency | — | #58 | Route labels omit the `{id:int}` constraint preserved in code/tests |

## G. Assessment

The independent capability audit and durable-evidence verification are complete, but **the slice is not complete or signed off**: the human comparison and approver review remain pending on #163. No approval or sign-off is claimed. The approved UI/API/security divergences are documented and accounted for; no implementation gap was found in the reviewed write flows.

The GitHub run metadata independently confirms this repository, workflow `.github/workflows/afs-acceptance.yml`, `workflow_dispatch`, `main`, commit `2b175dd8ba4e654577a7611183a50982ee4434e3`, attempt 1, and successful graph, acceptance and publish jobs. Artifact `afs-acceptance-2b175dd8ba4e654577a7611183a50982ee4434e3-51942404610-1` (artifact ID `17910554154`) was published at branch `afs/acceptance/51942404610-1` and retained through 2027-01-25. `afs-acceptance verify` passed for the exact run/commit, including execution-input and artifact-hash checks; its unchanged `result.json` is committed at `.migration/evidence/acceptance-runs/51942404610-1.json` (SHA-256 `22ed4c8ed456a4d813a5be09249129ff60d8481ecc94fcc888e213c1cf55a16a`).

The verified run reports build, format, tests (85 passed), spec (71 cases, 0 failed, 0 pending), CRAP and full mutation as passing. Full mutation is `score=0.957`, threshold `0.8`, 45 killed, 2 survived, `base=all`; the survivors are copied unchanged to `.migration/evidence/mutants/164.md`. The separate `afs-run` spec-mutation report for this Auditor session is `n/a: no-runner-for-language` (seven C# files; no C# spec-mutation runner), not a measured score or a capability gap. Acceptance journal rows were appended unchanged to `.migration/evidence/runs/164.md`.
