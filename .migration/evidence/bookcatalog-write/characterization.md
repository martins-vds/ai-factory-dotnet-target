# BookCatalog write characterization — recorded observations

Source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`. [Windows recording run 51680854183](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51680854183) recorded the two write files merged in PR #84. The recorder ran the request files in order in one running app; the second starts after the deletions in the first. The JSON files are the observations, not the source-based predictions below. The requests specify `form_from` for token-bearing posts; redirects were not followed.

## Predicted versus observed

Predictions here are limited to the action/model behavior inventoried in the write ledger; an HTTP status or message not predicted there is an observation, not a confirmed prediction. Each exchange below is in `.migration/characterization/bookcatalog-write-1-seeded.json` unless marked **empty**, meaning `.migration/characterization/bookcatalog-write-2-empty.json`.

| Exchanges | Prediction | Recorded outcome and comparison |
|---|---|---|
| `create-without-antiforgery`, `edit-without-antiforgery`, `delete-without-antiforgery` | Token required; reject the POST. | Each returned 500, reporting the required anti-forgery cookie absent. Rejection matches; the status and exception page were not predicted. See the closed anti-forgery ruling #91. |
| `create-form-seeded`, **empty** `create-form-empty` | Render Create form without loading catalog data. | Both 200 with Create form and hidden token. Rendering matches; absence of a database read is not established by HTTP. |
| `create-missing-title`, `create-missing-author` | Invalid model redisplays Create. | 200 with respective “The Title field is required.” / “The Author field is required.” messages. Matches. |
| `create-year-below-range`, `create-year-above-range` | 1799 and 2101 invalid; redisplay Create. | Both 200 with “The field Published Year must be between 1800 and 2100.” Matches. |
| `create-isbn-over-limit` | 14 characters invalid; redisplay Create. | 200 with “The field ISBN must be a string with a maximum length of 13.” Matches. |
| `edit-form-seeded` | Render the requested existing book. | 200 with Edit form for ID 1, populated fields and hidden token and ID. Matches. |
| `edit-lower-year-and-short-isbn` | Valid edit saves editable fields, not posted CreatedDate, and redirects. | 302 `Location: /`; the subsequent details exchange below establishes the observed state. Matches. |
| `edited-seeded-book` | Details reflect the edit and preserve the original date. | 200 displays `Edited + & = % café`, `Writer & Co`, `X-1`, 1800, ACTIVE and March 15, 2001, not the posted 1900-01-01. Matches. The special characters survived the form submission and HTML rendering. |
| `edit-missing-title`, `edit-missing-author` | Invalid model redisplays Edit. | 200 with the respective required-field messages above. Matches. |
| `edit-year-below-range`, `edit-year-above-range` | 1799 and 2101 invalid; redisplay Edit. | Both 200 with the range message above. Matches. |
| `edit-isbn-over-limit` | 14 characters invalid; redisplay Edit. | 200 with the maximum-length message above. Matches. |
| `edit-upper-year-and-maximum-isbn` | 2100 and 13-character ISBN are valid; save and redirect. | 302 `Location: /`. The response confirms the redirect, not a subsequent read of those values. Matches the predicted response. |
| `edit-missing-book`, `edit-form-missing-book` | Valid edit POST and form GET for an absent book return 404. | Each 404. Matches. |
| `delete-form-seeded` | Render confirmation for the existing book. | 200 with Delete form, hidden token and ID. Matches. |
| `delete-seeded-book` | Delete existing book and redirect. | 302 `Location: /`; the following details exchange establishes absence. Matches. |
| `deleted-seeded-book` | A details lookup for the deleted ID returns 404. | 404. Matches. |
| `delete-missing-book` | Missing ID is a no-op followed by redirect (#20). | 302 `Location: /`. Redirect matches; no-op is not independently established by this response. |
| `delete-form-missing-book` | Missing book confirmation GET returns 404. | 404. Matches. |
| `delete-seed-2`, `delete-seed-3`, `delete-seed-4`, `delete-seed-5`, `delete-seed-6`, `delete-seed-7` | Each existing ID is deleted and redirects. | Each 302 `Location: /`; the following list is empty. Response matches. |
| `catalog-empty-after-seeded-deletes`, **empty** `empty-catalog-at-start` | Catalog has no active books after the deletions and remains so at the next file. | Both 200 with “No books found.” Matches the active-list prediction; it does not by itself prove the database has no inactive rows. |
| **empty** `create-encoded-short-isbn` | Valid 1800 and short ISBN create a book and redirect (#75). | 302 `Location: /`; the next exchange establishes the visible state. Matches. |
| **empty** `created-book-in-catalog` | Active list contains the created values. | 200 displays `AFS + & = % Café`, `Writer & Co`, `X`, 1800 and ACTIVE. Matches, including special characters. |

These are 36 exchanges. “Matches” compares only the specific prediction stated in the table; it does not assert that every source rule or database side effect was observed. No recorded comparison establishes a contradiction to those predictions. The new response to the old `bookcatalog-read.json#active-books-in-title-order` was not retained: the Windows job warned of drift (`drift=1`). The operator subsequently attributed it to the recorder's User-Agent in ruling #90; the changed response itself was not retained. The read spec and recording remain unchanged.

## Scope and gaps

- The existing test inventory remains as in the previous handoff: the pinned legacy MVC application has no legacy test project; the modernized application's `tests/BookCatalog.Tests/BehaviorTests.cs` is context, not a legacy oracle.
- Tokens in forms and the missing-cookie failure were recorded. Expired, mismatched and missing form-token cases were not separately recorded. The request documents form values, not the actual encoded bytes on the wire.
- Successful lower year 1800 and upper year 2100 were recorded, as were 1799 and 2101; 13- and 14-character ISBN and short non-ISBN strings were exercised. No POST was recorded at title/author maximum and one beyond, with null/missing optional values, invalid numeric input, or inactive state. No read after the upper-bound edit confirms persisted values. Create's server-generated date was not observed directly. Request more Windows exchanges before claiming complete boundary or state coverage.
- #20 (missing Delete POST) and #75 (short ISBN) were open at recording time and were subsequently ruled as described below. #18 concerns model changes and restart; these exchanges establish neither schema recreation nor its absence.
- Coverage was not collected by the Windows recorder; do not infer coverage or refresh the risk map from these recordings.

## Historical operator decision requests

The read JSON ruling #23 covers list and details only. Before authoring write-target expectations, please rule on:

1. What are the Create, Edit and Delete routes, methods, JSON input fields (including ID placement, nullable fields, `isActive` defaults and whether client-supplied `createdDate` is ignored), and handling of unknown fields?
2. For each success, which status, headers (including `Location` if any), and body/schema are returned? What value identifies a newly created book?
3. For each validation failure, missing/invalid ID, malformed JSON and absent/null/over-limit value, which status and body/error shape are required? The legacy evidence above supplies form HTML, 302, 404 and 500, not JSON.
4. Are anti-forgery tokens retained for JSON requests, replaced by another protection, or omitted? Decide the 500 exception-page quirk separately.
5. How should the unresolved missing-delete (#20) and ISBN (#75) quirks translate to this contract? Should Create/Edit/Delete GET form capabilities be replaced by JSON endpoints or handled as a separate UI?

At the time of this request no write JSON spec case was asserted. The subsequent rulings and write specs are described below.

## Continuation #120 — ruled JSON contract

The questions above record the state at the time of the Windows run, not the current decision status. The operator subsequently ruled the write JSON contract in #89, missing DELETE in #20, optional unformatted ISBN in #75, the read drift in #90 and the legacy antiforgery exception in #91. The write specs cite those rulings for JSON results; they do not represent the legacy HTML as JSON observations. The former MVC write rules remain described in the predictions and observations above; the write ledger rules now describe the approved JSON contract.

The three specs use public create requests to capture generated IDs and creation dates. PUT compares its date to the captured value, and DELETE and missing-book responses assert zero bytes. Malformed POST and PUT send the raw truncated object `{"title":` as `application/json`. The length and year boundaries in the JSON cases follow the rulings and model rules; the previously unrecorded title and author limits, nulls and inactive state are not new Windows observations.

The HTTP adapter cannot control time: checking a nonempty date or its equality across an update does **not** prove create uses exactly `DateTime.Now`. The ruling does not specify a particular malformed/missing-body problem member or the Functions host's unauthorized status/body, so these cases do not invent them. The generic problem cases check a 400 JSON object; the exact problem shape and host authorization remain to be independently verified. The Windows recording does not establish coverage, wire-level form encoding, create's server date, or persistence after the upper-bound edit. The historical read recording and read spec remain unchanged under #90.

## BWC-101 reconciliation and review gaps

- The MVC observations above are not JSON API observations. Closed #89 sets the write routes, responses and legacy validation rules; #20 changes missing deletion from the recorded redirect to an empty 404; #75 preserves the optional, unformatted ISBN; #91 replaces the recorded antiforgery exception with function-key protection. #23 supplies the ruled JSON representation.
- The write specs link each case to a ruling. They are pending implementation: #133 covers Create, #132 covers Edit/Delete, and #131 covers the shared mutation foundation. The four write ledger entries remain `status: pending`; tier A describes the recorded legacy boundary, not a passing target implementation.
- For operator review, the malformed and missing-body cases prove only a 400 JSON object, not that it is a problem body as #89 requires. The host function-key refusal and absence of exception details are not exercised by these cases. `createdDate` is checked for presence/preservation but neither its ISO 8601 representation (#23) nor `DateTime.Now` (#89) is fully proved. The HTTP adapter cannot set time, and RFC 3339 `date-time` validation alone would not prove the ruled System.Text.Json representation for every `DateTime` kind. These gaps are not additional legacy observations or permission to weaken the rulings.
- The mutation ledger cites observable create/edit/delete state changes, but these HTTP recordings do not directly inspect EF calls or database rows. In particular, the missing-delete redirect does not independently prove a no-op, and the upper-bound edit lacks a subsequent read. The source supports the corresponding predictions.
