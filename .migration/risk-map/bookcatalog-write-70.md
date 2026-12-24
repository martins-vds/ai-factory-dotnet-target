# BookCatalog write-source risk map

- Source: `microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Measured: 2026-12-24; lizard CSV and `.migration/harness/tools/crap.py --top 20`.
- Exclusions from `.migration/profile.yaml`: `*/packages/*`, `*/Scripts/*.min.js`, `*/obj/*`, `*/bin/*`.
- Methods: **17**. Coverage input: none; CRAP is the complexity ranking (`CCN² + CCN`).
- Above threshold (30): **0**.

## Highest-risk methods

| CRAP | CCN | Coverage | Method | Source location |
|---:|---:|---:|---|---|
| 12 | 3 | 0% | `BooksController.Edit(Book)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:65-85` |
| 6 | 2 | 0% | `BooksController.Details(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:23-31` |
| 6 | 2 | 0% | `BooksController.Create(Book)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:40-51` |
| 6 | 2 | 0% | `BooksController.Edit(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:53-61` |
| 6 | 2 | 0% | `BooksController.Delete(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:87-95` |

## Remaining methods

| CRAP | CCN | Coverage | Method | Source location |
|---:|---:|---:|---|---|
| 6 | 2 | 0% | `BooksController.DeleteConfirmed(int)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:99-108` |
| 6 | 2 | 0% | `BooksController.Dispose(bool)` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:110-117` |
| 6 | 2 | 0% | `MvcApplication.Application_Start()` | `shared-legacy-app/src/BookCatalog.Web/Global.asax.cs:14-32` |
| 2 | 1 | 0% | `Book.Book()` | `shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:30-34` |
| 2 | 1 | 0% | `ApplicationDbContext.ApplicationDbContext()` | `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:9-11` |
| 2 | 1 | 0% | `ApplicationDbContext.OnModelCreating(DbModelBuilder)` | `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:15-18` |
| 2 | 1 | 0% | `BookCatalogInitializer.Seed(ApplicationDbContext)` | `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:23-26` |
| 2 | 1 | 0% | `BookCatalogInitializer.SeedBooks(ApplicationDbContext)` | `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:28-42` |
| 2 | 1 | 0% | `FilterConfig.RegisterGlobalFilters(GlobalFilterCollection)` | `shared-legacy-app/src/BookCatalog.Web/App_Start/FilterConfig.cs:7-10` |
| 2 | 1 | 0% | `RouteConfig.RegisterRoutes(RouteCollection)` | `shared-legacy-app/src/BookCatalog.Web/App_Start/RouteConfig.cs:8-17` |
| 2 | 1 | 0% | `BooksController.Index()` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:13-21` |
| 2 | 1 | 0% | `BooksController.Create()` | `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:33-36` |

This best-effort map ranks static complexity only; zero coverage input is not a claim about runtime behavior or test coverage. Source files were not edited.
