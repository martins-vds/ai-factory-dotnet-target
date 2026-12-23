# SQL title ordering for BookCatalog reads

## Question
Which title collation and duplicate-title tie-breaking should `GET /api/books` reproduce when titles differ only by case or accents?

## Evidence
- Source: `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:15`
- Source ordering: `OrderBy(b => b.Title)`
- Characterization: ordinary seeded titles are ascending in source reading and the existing source test asserts ordinal title order.
- Characterization report: `.migration/evidence/bookcatalog-read/characterization.md`
- Why it looks wrong: EF6 translates ordering to SQL Server, so exact case/accent behavior depends on the database collation and is not established by source code or an edge recording.

## Impact
- Ledger capabilities: `books.list`
- Blocks: target boundary cases for case/accent tie behavior and duplicate titles

## Options
1. Preserve exactly (target reproduces the legacy SQL Server collation result)
2. Fix (target uses an explicit human-approved cross-platform ordering)
3. Other
