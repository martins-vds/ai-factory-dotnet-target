# BookCatalog write slice — independent Auditor re-audit

- **Scope:** `bookcatalog-write` (slice #70), acceptance issue #164
- **Audited commit:** `711475906cbaae6b4c7aa5c98595fca7b388b037`
- **Audit date:** 2026-12-26 UTC
- **Gate-7 verdict:** complete; this is not human sign-off or a decision to close #70.

## A. Graph refresh

The source graph was checked first with
`python .migration/harness/tools/check_graph_fresh.py --require source` and
`python .migration/harness/tools/graph_gate.py --side source`. Both passed for
the pinned source `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`; the graph contains
131 nodes and 157 edges, and its gate reports 15/15 entry points reaching data.
Source domain and endpoint queries show the Add Book, Edit Book and Delete Book
flows and the MVC write routes.

The repository's committed target graph was reported stale against the audited
source tree, so it was not used as acceptance evidence. Instead, I independently
verified AFS acceptance run
[51867973177, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51867973177):
GitHub reports `workflow_dispatch`, branch `main`, the expected exact commit,
and successful completion. `afs-acceptance verify` passed for that commit and
attempt. Its verified target graph is built for commit
`711475906cbaae6b4c7aa5c98595fca7b388b037` and source tree
`ea1087c52f7535768bf1995bc1dca4210497b641`. The target graph gate reports 90
nodes, 122 edges, 49 enriched edges, five owned endpoints, zero unowned
endpoints, and 5/5 entry points reaching data.

The acceptance graph's domain flows connect create (parse, validate, insert,
return), update (parse, validate, apply, return) and delete (receive, remove,
return) to the Book data path. Its endpoint paths are `POST /api/books`,
`PUT /api/books/{id}` and `DELETE /api/books/{id}`. The shortest PUT/DELETE
paths show the Book lookup edge; the target code and SQL Server tests below
confirm the subsequent update/removal. I found no graph/code disagreement or
unowned route. The target graph copy used for graph queries matched the verified
artifact hashes; its scratch query context did not identify a Git commit, so the
acceptance result and graph-check report are the authoritative commit evidence.

## B. Top-down findings

The source graph identifies the three write POST routes and the three GET form
routes. I verified the source controller and Create, Edit and Delete views
through the pinned-source read gate. The source forms carry anti-forgery tokens,
validation messaging and their respective fields/actions.

The target intentionally does not recreate those six UI capabilities. At the
audited commit, all six ledger entries (`books.create.get`, `books.edit.get`,
`books.delete.get`, and the three `*.screen` entries) are `deferred`, retain
their tier-A characterization evidence, and cite operator ruling #89. The
decision in #89 explicitly chooses a JSON API and defers the forms/screens as
UI. This independently verifies the former #166 finding was reconciled by
merged PR #171; the entries are not silently missing.

For the in-scope API flows, the accepted customer specs and target code cover
the ruled request/response contract: create is 201 with Location and body,
update is 200 with body, delete is 204 empty, and missing update/delete is 404
empty. Required fields, length and year bounds, optional ISBN, omitted defaults,
malformed/missing JSON, and validation/problem responses are represented in the
specs and tests.

## C. Bottom-up findings

The three HTTP functions route through `BookMutations` to the EF Core
`BookCatalogDbContext` and `Book` table. Inspection confirms create validates,
assigns a server creation date, and persists; update validates, finds the
route-ID row and changes only editable fields; delete finds and removes the
requested row. SQL Server-backed tests assert persisted values, preserved
identity/creation date, validation non-persistence, and missing-row behavior.
The acceptance run's services check and full test suite passed.

The former #165 host-boundary claim is resolved for the requested no-key
behavior. At the audited commit, the tests start the Functions host with
`--enableAuth`, send POST, PUT and DELETE without a key, assert 401 and no
exception details, and assert the stored rows are unchanged. Separate
auth-disabled host controls assert the corresponding successful writes and
persisted state; reflection tests assert `AuthorizationLevel.Function`.
These tests passed in the verified acceptance run and were merged in PR #170.
No successful request with a valid key is claimed here: operator ruling #51
defers live function-key enforcement to the deployment slice.

## D. Capability coverage

All 10 ledger entries for `bookcatalog-write` were inspected. `validate.py
.migration` passed before the audit evidence was added; the acceptance tests and
spec run passed for the exact audited commit.

| Ledger entry | Target / disposition | Evidence inspected | Gate-7 result |
|---|---|---|---|
| `books.create` | `BooksCreateFunctions`, `BookMutations` | Create spec; SQL Server tests; real-host no-key refusal and auth-disabled success | Present; passing |
| `books.edit` | `BooksEditDeleteFunctions` | Edit spec; SQL Server tests; real-host no-key refusal and auth-disabled success | Present; passing |
| `books.delete` | `BooksEditDeleteFunctions` | Delete spec; SQL Server tests; real-host no-key refusal and auth-disabled success | Present; passing |
| `catalog.book-mutations` | `BookMutations`, `BookCatalogDbContext` | SQL Server mutation, validation and persistence tests | Present; passing |
| `books.create.get` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |
| `books.edit.get` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |
| `books.delete.get` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |
| `books.create.screen` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |
| `books.edit.screen` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |
| `books.delete.screen` | Approved deferred UI | Characterization report; approval #89 | Deferred; approved |

No unapproved gap was found in the five classes: missing capability, misplaced
responsibility, broken flow, missing integration, or untested path. Approved
behavioral divergences were checked against their rulings: JSON API and UI
deferral (#89), missing DELETE as empty 404 (#20), optional unformatted ISBN
(#75), and function-key protection replacing the legacy anti-forgery exception
(#91). The deployment-specific live key check remains deferred by #51.

## E. Tickets created

No new gate-7 capability ticket was required. The former #165 no-key host-test
claim is covered by the merged #170 tests; the six deferred UI ledger entries
from #166 are reconciled by merged PR #171.

Issue #167 tracks the C# customer-spec mutation runner. The runner was **not
measured** by harness `deaf56e`; the acceptance run reports 69 passing
customer-spec cases, not a spec-mutation score. Tracker status does not establish
measurement, and the missing runner is not a gate-7 capability gap.

Issue #163 remains open for the operator's human comparison. It now links the
fresh exchange file in the acceptance artifact branch at
`afs/acceptance/51867973177-1/exchanges/spec-0.json`; this audit also copied
that file unchanged to `.migration/evidence/bookcatalog-write/spec-0.json`.
That exchange is evidence for the comparison, not a sign-off.

## F. Final gap list

No unresolved gate-7 capability gaps at the audited commit. The six UI entries
are human-approved deferrals, not silent losses. The missing C# spec-mutation
runner remains unmeasured and is tracked separately in #167; no score is claimed.
The operator's human comparison remains pending on #163.

## G. Assessment

**Gate-7 verdict: complete** for `bookcatalog-write` at
`711475906cbaae6b4c7aa5c98595fca7b388b037`. This does not mean the migration
or slice has human sign-off. Issue #163's human comparison is pending. This
audit does not alter tracker status; issue #70 remains open as of this audit
pending the operator's comparison and acceptance process.

The verified AFS acceptance run passed build, idiom, tests (85 passed),
customer specs (69 passed, 0 failed, 0 pending), CRAP and full mutation. Full
mutation was `0.957` against `0.8` (45 killed, 2 survived, 7 files, `base=all`);
the unchanged survivor report is committed at
`.migration/evidence/bookcatalog-write/mutants.md`. No C# spec-mutation score
was produced or inferred.

The verified artifact is
`afs-acceptance-711475906cbaae6b4c7aa5c98595fca7b388b037-51867973177-1`;
GitHub reports 30-day retention, expiring `2027-01-25T00:21:31Z`. The unchanged
machine result, acceptance journal rows, customer-spec exchange and survivor
report are committed in the paths linked from the Auditor return.
