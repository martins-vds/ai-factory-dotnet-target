# Missing anti-forgery cookie returns an exception page

## Question
The three write POSTs return HTTP 500 and an exception page when the anti-forgery cookie is absent. Preserve, fix, or do something else?

## Evidence
- Source: `books.create`, `books.edit` and `books.delete` ledger entries, at source pin `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- Characterization: `.migration/characterization/bookcatalog-write-1-seeded.json`, exchanges `create-without-antiforgery`, `edit-without-antiforgery` and `delete-without-antiforgery`: each POST receives 500 and a page saying the required anti-forgery cookie is not present.
- Why it looks wrong: a missing request token results in a server-error page containing exception details.

## Impact
- Ledger capabilities: `books.create`, `books.edit`, `books.delete`
- Blocks: write implementation under martins-vds/ai-factory-dotnet-target#70

## Options
1. Preserve exactly and pin a test.
2. Fix and record the divergence with human approval.
3. Other.
