# BookCatalog read endpoints — tier-C characterization

Source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`

## Tier attempt

- Profile tier: B.
- A writable source copy was created with `.migration/harness/tools/afs-source-copy`.
- The legacy project is .NET Framework 4.8 / ASP.NET MVC 5 and cannot execute in this Linux tier-B session; the first isolation build was not possible at this environment.
- The configured SQL Server test service was not reachable: Docker's x86_64 SQL Server image cannot execute on this ARM host (`exec format error`). No SQLite or in-memory substitute was used for characterization.
- Result: source-derived/spec-derived characterization (tier C) rather than runtime observation. The profile ledger notes below are therefore `characterization_tier: C`.

## Graph-first source reads

- `BooksController.Index`: source location `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:13-21`
- `BooksController.Details`: `...:23-31`
- `Book`: `shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:6-35`
- Seed: `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:19-38`
- MVC route: `shared-legacy-app/src/BookCatalog.Web/App_Start/RouteConfig.cs:8-17`

## Predicted vs observed

Runtime observation was not available, so no match/difference count can be claimed. Predictions below come only from source reading and existing source tests.

The active filter, title ordering, active and inactive details, and missing-id cases are removed from the current spec pending Windows recordings requested in `.migration/characterization/requests/bookcatalog-read.yaml`. BCR-101 will replay those recordings; seed positions are not observed identity guarantees. The current JSON-shape cases cite ruling #23, not legacy output. The details shape case uses id 1 provisionally; BCR-101 must establish its starting state.

The empty active-set case also moves to BCR-101: its expected `200 []` is from ruling martins-vds/ai-factory-dotnet-target#23, and its setup is deferred to BCR-101's HTTP adapter reset fixture strategy, with reset built in BCR-102. No empty-state setup or recording is claimed here.

Ruling martins-vds/ai-factory-dotnet-target#24 specifies SQL Server's `SQL_Latin1_General_CP1_CI_AS` collation (case-insensitive, accent-sensitive) and ascending Id as a tie-break; legacy tie ordering remains unrecorded.

| Case | Reading prediction | Source evidence | Result |
|---|---|---|---|
| List | 200; active rows only | `Where(b => b.IsActive)` | source-derived |
| List order | ascending title | `OrderBy(b => b.Title)` | source-derived |
| Empty list | no active books -> empty collection in target JSON decision | legacy empty view rule | source-derived |
| Existing details | 200 matching book, even if inactive | `db.Books.Find(id)` has no active filter | source-derived |
| Missing details | 404 for a missing id | `HttpNotFound()` | source-derived |
| Integer route | negative or 0 may route; missing value 404 | Details uses integer id and Find | source-derived |
| Null fields | imported ISBN null and PublishedYear null survive | existing source test | source-derived |

## Approved customer behavior

- `GET /api/books`
  - HTTP GET only; target host/auth are separately governed.
  - 200 JSON on success.
  - Include only `IsActive == true`.
  - Order by `Title` ascending.
  - Empty active set: 200 and `[]`.
- `GET /api/books/{id:int}`
  - 200 JSON for the matching integer id.
  - Details are not filtered to active: an inactive book is retrievable by id.
  - Missing id: 404.
  - Non-integer path does not satisfy `{id:int}` and is outside this route.
- Book fields exposed by the source entity:
  - `Id`
  - `Title`
  - `Author`
  - `ISBN` (nullable)
  - `PublishedYear` (nullable)
  - `IsActive`
  - `CreatedDate`
- Null/edge cases:
  - `ISBN: null` is legal.
  - `PublishedYear: null` is legal.
  - `PublishedYear` has source range 1800 through 2100 when present.
  - `Title` and `Author` are required and constrained to 200 and 100 characters.
  - `ISBN` is optional and constrained to 13 characters.

## Seed-derived values

The source seed contains seven records. Six are active and ordered by title in the list. The one inactive record is The Matrix: The Shooting Script.

| Id (source seed position) | Title | Author | ISBN | PublishedYear | IsActive |
|---:|---|---|---|---:|---|
| 1 | The Hitchhiker's Guide to the Galaxy | Douglas Adams | 9780345391803 | 1979 | true |
| 2 | Design Patterns: Elements of Reusable OO Software | Gamma, Helm, Johnson, Vlissides | 9780201633610 | 1994 | true |
| 3 | The Pragmatic Programmer | David Thomas, Andrew Hunt | 9780135957059 | 1999 | true |
| 4 | Clean Code | Robert C. Martin | 9780132350884 | 2008 | true |
| 5 | The Lord of the Rings | J.R.R. Tolkien | 9780618640157 | 1954 | true |
| 6 | Jurassic Park | Michael Crichton | 9780345370778 | 1990 | true |
| 7 | The Matrix: The Shooting Script | Andy & Larry Wachowski | 9781557044488 | 2001 | false |

Seed row positions are source seed order, not an observed database identity contract.

## Existing source-test inventory

- `Index_filters_inactive_books_sorts_titles_and_shows_user_agent` asserts six active rows, ordinal title order, Matrix absent, and HTTP 200 for the CSS route.
- `Missing_records_return_404` asserts Details/Edit/Delete return 404 for id `2147483647`.
- `Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` asserts an inactive imported record can be addressed by Details, null ISBN/PublishedYear survive, and creation timestamp survives editing.

## Undefined behavior / quirk candidates

- JSON property names and serialization names were never a legacy MVC JSON contract.
- JSON casing and `CreatedDate` representation are decided by ruling #23, not legacy JSON.
- SQL Server case, accent and duplicate-title ordering is governed by ruling #24; legacy outcomes still require recording.
