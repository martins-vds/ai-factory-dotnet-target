# Book list labels the current render time as “Last updated”

## Question
The list view prints `DateTime.Now` as “Last updated” for each rendered response; should the JSON list preserve this timestamp, omit it as UI-only metadata, or do something else?

## Evidence
- Source: `flow:browse-catalog`; `shared-legacy-app/src/BookCatalog.Web/Views/Books/Index.cshtml:57` at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Characterization: source-only (tier C); the Razor view formats `DateTime.Now` as `MM/dd/yyyy HH:mm:ss` immediately after listing records. Not runtime-characterized.
- Why it looks wrong: the label implies a persisted data-update timestamp, but the code emits the current render time; the approved JSON representation does not say whether this view-only value survives.

## Impact
- Ledger capabilities: `books.list.last-updated`
- Blocks: target implementation of `GET /api/books` response shape until the human decides

## Options
1. Preserve exactly (include a request-time timestamp in JSON; pin a test)
2. Fix/omit (record the approved divergence in the ledger)
3. Other
