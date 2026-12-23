# GET book list exposes the request User-Agent

## Question
The MVC list action reads the request `User-Agent` and renders it as “YOUR BROWSER” in the page; should the JSON list preserve this value, omit it as part of the HTML-to-JSON transformation, or do something else?

## Evidence
- Source: `function:shared-legacy-app/src/BookCatalog.Web/Controllers/BooksController.cs:17-18`; `shared-legacy-app/src/BookCatalog.Web/Views/Books/Index.cshtml:67-70` at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Characterization: source-only (tier C); code assigns `HttpContext.Request.UserAgent` to `ViewBag.UserAgent`, and the view emits it when non-null. Not runtime-characterized.
- Why it looks wrong: a browser-identification string is an unexpected part of a book-list representation, and the approved JSON decision does not state whether this visible field is retained.

## Impact
- Ledger capabilities: `books.list.user-agent`
- Blocks: target implementation of `GET /api/books` until the human decides the JSON representation

## Options
1. Preserve exactly (include the request User-Agent in JSON; pin a test)
2. Fix/omit (record the approved divergence in the ledger)
3. Other
