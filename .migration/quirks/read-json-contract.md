# JSON field contract for BookCatalog read endpoints

## Question
What JSON field names and representations should the target use for book reads: preserve a defined legacy representation, use a target convention, or choose another contract?

## Evidence
- Source: `shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:6-35`
- Characterization: The legacy app renders MVC HTML, not JSON. The entity exposes `Id`, `Title`, `Author`, `ISBN`, `PublishedYear`, `IsActive`, and `CreatedDate`.
- Characterization report: `.migration/evidence/bookcatalog-read/characterization.md`
- Operator decision: JSON response representation, `martins-vds/ai-factory-dotnet-target#15`
- Why it looks wrong: the decision defines JSON but does not define property casing or `CreatedDate` serialization.

## Impact
- Ledger capabilities: `books.list`, `books.details`, `catalog.book-entity`
- Blocks: implementation of exact JSON field names and date representation

## Options
1. Preserve exactly (target chooses a human-approved representation matching an oracle)
2. Fix (target uses ASP.NET Core JSON conventions; record the divergence)
3. Other
