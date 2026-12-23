# Deleting a missing book redirects instead of returning 404

## Question
When `DeleteConfirmed` receives an id that is not present, the source skips deletion and redirects to `Index`; should the target preserve that response, return 404, or do something else?

## Evidence
- Source: graph `flow:remove-book`; `shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:99-108` at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Characterization: source-only (tier C); the null branch performs no delete and execution reaches `RedirectToAction("Index")`. Not runtime-characterized.
- Why it looks wrong: the domain graph states unknown book ids return 404, while this delete POST redirects successfully for a missing id.

## Impact
- Ledger capabilities: `books.delete.missing`
- Blocks: any future target implementation of delete behavior

## Options
1. Preserve exactly (redirect for a missing id; pin a test)
2. Fix (return 404 and record the divergence in the ledger)
3. Other
