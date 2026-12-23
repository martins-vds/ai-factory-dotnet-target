# BookCatalog source risk map

- Source: `microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Methods measured: **17**
- CRAP above profile threshold 30: **0**
- Coverage input: none; CRAP scores therefore reduce to the complexity ranking (`CCN² + CCN`).
- Exclusions applied from `.migration/profile.yaml`: `*/packages/*`, `*/Scripts/*.min.js`, `*/obj/*`, `*/bin/*`.
- Toolchain: `lizard --csv` and `.migration/harness/tools/crap.py --top 20`, run 2026-12-23.

## Highest-risk methods

| CRAP | CCN | Coverage | Method | Source location |
|---:|---:|---:|---|---|
| 12 | 3 | 0% | `BooksController.Edit(Book)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:65-85` |
| 6 | 2 | 0% | `BooksController.Details(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:23-31` |
| 6 | 2 | 0% | `BooksController.Create(Book)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:40-51` |
| 6 | 2 | 0% | `BooksController.Edit(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:53-61` |
| 6 | 2 | 0% | `BooksController.Delete(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:87-95` |

This is a best-effort complexity map, not evidence of runtime coverage or behavior. The harness output also ranks `DeleteConfirmed(int)` and `Application_Start()` at CRAP 6.
