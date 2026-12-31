# DRILL-05 — bookcatalog-read audit

- Audited code commit: `5b9825457b0126a564e0234b480645aea3bfbf90`; source: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`; date: 2026-12-31.
- Drill only: no issues opened; all gap tickets are null. No acceptance run exists for this commit. No acceptance test, spec, mutation, or human sign-off is claimed.

## Graph and flow checks

The source freshness check and source graph gate passed. Both source anchors reach `Book`. A deterministic working-tree target graph check also reported both target anchors reaching `Book`; it is a local check, not acceptance evidence. The committed target graph was built at `803c18a9986779ac3b56bf6adb1914aa0df38d6f` and is stale for this code. Its summaries describe a SQL read and unconditional lookup, but the code below contradicts those summaries. The graph's paths alone do not prove provider selection or conditional execution.

The pinned source Index filters active books and orders by title, and Details finds the requested ID without an active filter: `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.source/shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:11-30`. The approved target list and details contracts are in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/spec/bookcatalog-read/books-list.yaml:1-76` and `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/spec/bookcatalog-read/books-details.yaml:1-102`.

## Gaps

1. **Integration — `catalog.localdb`**: `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/Program.cs:10-13` requires a connection string but ignores it and registers `UseInMemoryDatabase`. Neither endpoint reads the configured SQL catalog. The list handler and its query are connected in code, but to this wrong store; the intended SQL collation is in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/BookQueries.cs:7-12`. The source store and the unresolved production data fate are recorded in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/ledger/catalog.localdb.yaml:3-24`. Ticket: null.
2. **Broken flow — `books.details`**: `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/BooksFunctions.cs:15-22` calls `FindAsync` only for negative IDs and returns 404 for every nonnegative ID, even when present. This independently breaks both positive fixture requests 101 and 106, active and inactive, expected to return 200 by the details spec. The underlying query itself is unfiltered by activity (`/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/BookQueries.cs:14-15`). Ticket: null.
3. **Broken flow — `application.errors`**: the same nonnegative-ID shortcut and in-memory registration mean a request for ID 2147483647 cannot exercise the unavailable SQL database and instead returns 404. The approved target response to an unhandled database failure is 500 without exception details (`/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/ledger/application.errors.yaml:10-18`); the host test explicitly expects that outcome with this ID (`/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/tests/BookCatalog.Functions.Tests/BooksHttpTests.cs:147-175`). This is a code-based conclusion, not an executed test result. Ticket: null.
4. **Untested — `books.list`**: no verified acceptance run for this commit establishes the populated SQL → HTTP → ordered JSON path. Query tests construct their own SQL context (`/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/tests/BookCatalog.Functions.Tests/BookQueriesTests.cs:7-50`), bypassing production DI; the host test at `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/tests/BookCatalog.Functions.Tests/BooksHttpTests.cs:61-85` covers only an empty active set. Spec cases exist, but no current verified run proves them. Ticket: null.
5. **Untested — `books.details`**: no verified acceptance run for this commit establishes seeded SQL → host → positive active/inactive ID → JSON. The handler test includes an existing inactive book (`/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/tests/BookCatalog.Functions.Tests/BooksFunctionsTests.cs:52-65`) but constructs its own SQL context; host tests at `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/tests/BookCatalog.Functions.Tests/BooksHttpTests.cs:92-145` cover missing and non-integer IDs. The spec has positive cases, but no current verified run proves them. Ticket: null.

## Coverage of all 15 slice ledger entries

| Entry | Audit disposition |
|---|---|
| `books.list` | Handler and query exist; wrong store and unverified populated end-to-end path: gaps 1, 4. |
| `books.details` | Handler and query exist; wrong store, ID shortcut and unverified end-to-end path: gaps 1, 2, 5. |
| `catalog.localdb` | Configured SQL integration is absent: gap 1. Production data fate is separate. |
| `catalog.request-data-chain` | Handler → query → context exists in code, but ends at the wrong store and details skips the query for nonnegative IDs: gaps 1, 2. |
| `catalog.book-entity` | Read fields exist in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/Book.cs:5-20`; actual SQL-to-JSON representation remains unproved: gaps 1, 4, 5. Write defaults/validation are outside this read audit. |
| `catalog.routing` | GET routes, integer constraint and function authorization metadata exist in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/src/BookCatalog.Functions/BooksFunctions.cs:9-19`; live key enforcement is deferred by `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/ledger/catalog.routing.yaml:18-28`. End-to-end evidence remains gaps 4, 5. |
| `catalog.startup-wiring` | Host and DI registrations exist, but database provider is wrong: gap 1. Legacy lifecycle and write remainders are separate. |
| `application.errors` | Dropping legacy exception exposure is approved; the requested database-failure path is broken: gap 3. |
| `catalog.sample-seed-data` | Production sample seeding dropped with approval #52; no seed call in the inspected host startup. |
| `catalog.startup.schema-initialization` | Legacy destructive initialization dropped with approval #18; no schema initialization call in the inspected host startup. |
| `books.list.screen`, `books.details.screen`, `books.shared-layout` | UI deferred with approval #15; HTML-to-JSON is intentional, not a missing read API. |
| `books.list.user-agent`, `books.list.last-updated` | Display-only values excluded from JSON by #23 and from this read slice by the operator comments on #17 and #19; ledger entries remain pending and should be reconciled separately, not silently counted as migrated. |

The approved dispositions are recorded in the corresponding files under `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/ledger/`. Current test files and historical journal references are not proof that tests passed on this commit.

## Evidence and verdict

The local source graph checks and working-tree graph inspection were performed in this audit; the setup probe is recorded in `/home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/evidence/runs/DRILL-05.md`. Existing source recordings and target specs were inspected, not replayed. Build, spec, test and full-mutation results for this commit are unavailable; no human check was performed. `gaps-remain`: correct the SQL integration and details/error flows, then obtain independent, verified end-to-end acceptance evidence and sign-off. This drill did not file follow-up issues.
