# BookCatalog write slice

**Review only — not published or dispatched.** Parent: [issue #70](https://github.com/martins-vds/ai-factory-dotnet-target/issues/70). Operator approval is required before tickets are published or Migrators start.

## Vertical slice

`bookcatalog-write` replaces the legacy MVC Create, Edit and Delete POST flows with Azure Functions:

- `POST /api/books` creates a book and returns `201`, `Location: /api/books/{id}` and the JSON book.
- `PUT /api/books/{id}` updates an existing book and returns `200` with JSON; missing IDs return empty `404`.
- `DELETE /api/books/{id}` removes an existing book and returns `204`; a missing book returns empty `404`.

Source and target anchors are in `.migration/slices/bookcatalog-write.yaml`. The source directed paths use the exact ASP.NET MVC POST endpoints; the target data paths are the three ruled JSON endpoints. The existing read slice continues to own `GET /api/books` and `GET /api/books/{id}`. No legacy GET form or HTML screen is planned here.

Validation and response rules come from the merged write customer spec and the resolved rulings: create/edit title and author limits, ISBN and year bounds, JSON status/response rules, missing IDs and unknown/client-managed fields. The spec is evidence for the approved target contract, not a claim that every generated or legacy detail was Windows-observed.

## Tickets and concurrency

1. **BWC-101 — afs-characterizer:** reconcile the merged spec, evidence report and the three write ledgers. No implementation file is in scope.
2. **BWC-102 — afs-migrator (data):** shared EF Core mutations, model/database wiring and routing support. This is the shared foundation and does not implement an HTTP write anchor.
3. **BWC-103 — afs-migrator:** create the isolated `POST /api/books` function and its own test file.
4. **BWC-104 — afs-migrator:** create isolated `PUT /api/books/{id}` and `DELETE /api/books/{id}` functions and its own test file.

After BWC-101 and BWC-102, BWC-103 and BWC-104 are genuinely concurrent: they own disjoint production and test files and build disjoint target anchors. The full file scopes are authoritative in `.migration/plan/bookcatalog-write.tickets.yaml`.

## Dependency and test design

BWC-102 is before BWC-103 and BWC-104 because both need a common mutation seam and DbContext/model support. BWC-103 is not allowed to change BWC-104's files. BWC-104 is not allowed to change BWC-103's files. There is no shared production function file to extend: implementation is isolated in separate partial-function modules behind the same host and registered at startup.

Tests use the profile's dedicated SQL Server reset and the existing SpecReset service; they must run against real SQL Server, not an in-memory substitute. The characterizer ticket does not prove implementation equivalence. Migrator acceptance must run the customer spec and ordinary profile gates on the actual Functions host. BWC-102 is a persistence foundation, not a legacy data migration: no snapshot, import/export pipeline or `data` specialty is in scope.

## Hot spots and data

The write risk map has no source method above CRAP 30. `BooksController.Edit(Book)` is highest at CRAP 12, but the map is static and no method exceeds the profile threshold, so no design-only hot-spot ticket is justified. No snapshot, mapping, loader or reconciliation work is authorized: this slice performs live EF Core writes and uses the test reset only for per-case fixtures. `data_slices: []` for the plan-level migration classification.

## Capability accounting

| Ledger entry | Planned treatment |
|---|---|
| `books.create` | BWC-101 characterizes and reconciles; BWC-103 implements and verifies `POST /api/books`. |
| `books.edit` | BWC-101 characterizes and reconciles; BWC-104 implements and verifies `PUT /api/books/{id}`. |
| `books.delete` | BWC-101 characterizes and reconciles; BWC-104 implements and verifies `DELETE /api/books/{id}`. |
| `catalog.book-mutations` | BWC-101, then BWC-102; shared EF Core mutation foundation. |
| `catalog.localdb` | BWC-102 may replace write-side test/runtime access, but production SQL Server/legacy LocalDB migration remains a separate decision. |
| `catalog.routing` | BWC-102 / implementation routes; legacy MVC routes remain source-only for this slice. |

The three write ledgers remain `pending` or characterization status until Migrator evidence is merged. This plan does not migrate or approve any legacy UI, read, startup, sample-seed or data-lifecycle capability not directly needed by the write anchors.

## Closed rulings and acceptance follow-up

- Quirk #91 is closed with a **Fix** ruling: the legacy anti-forgery 500 exception page does not carry over to the JSON API. Requests use the function key per #51.
- Quirk #18 is closed with a **not migrated** ruling: startup does not create, alter, or drop the database schema. Production schema management is outside this slice and belongs to a later decision.
- The acceptance human check is deferred; it requires an issue with exact comparisons, a due date no more than 30 days ahead, and martins-vds sign-off.
- Exact target Graph ownership must be verified after implementation and at acceptance with a working-tree target graph and the target acceptance graph.

No unmapped write capability remains: all write-ledger entries in this slice map to BWC-101 or an implementation ticket.
