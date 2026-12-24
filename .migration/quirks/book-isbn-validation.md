# ISBN accepts arbitrary short text

## Question
The Book model limits ISBN to 13 characters but declares no ISBN format or checksum validation. Preserve this, validate ISBNs, or do something else?

## Evidence
- Source: `class:shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:Book`, `shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:18-19` and `Views/Books/Create.cshtml:34-37`, `Views/Books/Edit.cshtml:35-38`, at b5a660551c75405a0a1e5ac7e7cdc06379b429c8.
- Characterization: source-only; the annotation and form set a maximum length, not an ISBN format or checksum. Runtime behavior has not been recorded.
- Why it looks wrong: a field called ISBN can accept short non-ISBN text.

## Impact
- Ledger capabilities: `catalog.book-entity`, `books.create`, `books.edit`
- Blocks: future implementation tickets whose ISBN validation depends on this decision.

## Options
1. Preserve exactly and pin it with a test.
2. Fix and record the divergence with human approval.
3. Other.
