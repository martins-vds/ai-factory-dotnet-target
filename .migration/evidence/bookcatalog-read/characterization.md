# BookCatalog read endpoints — Windows recordings and customer spec

Source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`

## Evidence tier and limitations

The six exchanges in `.migration/characterization/bookcatalog-read.json` were recorded by the Windows
workflow from the pinned source (recording PR #30). They are tier-A observations of the legacy HTTP
responses. This Linux session cannot execute the .NET Framework 4.8 / IIS Express / LocalDB application
or reproduce those observations locally. Its attempted tier-B isolation build was unavailable.

The recorded legacy responses are HTML. Per the operator ruling on #34, each applicable spec replay
uses `when.replay.as` and compares status only (`body: ignore`); the replay does not claim that HTML
matches target JSON. The approved JSON fields, null handling, and `DateTime` serialization come from
ruling #23, not from a legacy JSON response. The expected target data and IDs below are a deterministic
test fixture, not observed legacy values or guarantees about legacy database identity.

The list recording does expose six active books in title order and omits the inactive Matrix book.
Details for recorded ids 1 and 7 return 200, including the inactive record; recorded ids
2147483647, 0, and -1 return 404. The rendered 404 bodies are IIS error HTML. Target 404 responses
follow ruling #23 instead; this spec checks the recorded status only.

## Fixed target fixture

BCR-102's isolated SQL Server reset must load this exact dataset before every spec case. IDs are
explicitly chosen for the target fixture and are not inferred from, or attributed to, legacy seed IDs.
All `createdDate` values below are fixed `DateTimeKind.Unspecified` values; the ruling's default
System.Text.Json representation has no timezone suffix for these values.

| Id | Title | Author | ISBN | Published year | Active | Created date |
|---:|---|---|---|---:|:---:|---|
| 101 | alpha | Ada Alpha | 9780000000101 | 2001 | true | 2020-01-02T03:04:05 |
| 102 | Alpha | Alan Beta | null | null | true | 2021-02-03T04:05:06 |
| 103 | Beta | B. Reader | 9780000000103 | 2003 | true | 2022-03-04T05:06:07 |
| 104 | Eclair | C. Reader | 9780000000104 | 2004 | true | 2023-04-05T06:07:08 |
| 105 | Éclair | D. Reader | 9780000000105 | 2005 | true | 2024-05-06T07:08:09 |
| 106 | Hidden book | H. Reader | null | null | false | 2025-06-07T08:09:10 |

Expected list order is ids 101, 102, 103, 104, 105: `alpha` and `Alpha` compare equal under
`SQL_Latin1_General_CP1_CI_AS`, so the ruling's ascending-Id tie-break puts 101 first; the accent
in `Éclair` remains significant, so it is distinct from `Eclair`. The inactive row is retrievable
by its explicit fixture id but excluded from the list.

The active-detail case requests target id 101; inactive-detail requests id 106. The three recorded
not-found exchanges are mapped to their corresponding target ids by `when.replay.as`. None of these
target fixture IDs claims correspondence to the legacy request IDs.

## Observed versus predicted legacy behavior

| Recording exchange | Source-reading prediction | Recorded Windows response | Result |
|---|---|---|---|
| `active-books-in-title-order` | 200; active books only, title ordered | 200 HTML; six active rows in title order, inactive Matrix omitted | Match |
| `active-book-details` | 200 for an existing active book | 200 HTML for the recorded details request | Match |
| `inactive-book-details` | 200 for an existing inactive book; no active filter | 200 HTML for the recorded inactive details request | Match |
| `missing-book-details` | 404 for an id with no book | 404 IIS error HTML | Match |
| `zero-book-details` | 404 when no book has id zero | 404 IIS error HTML | Match |
| `negative-book-details` | 404 when no book has id -1 | 404 IIS error HTML | Match |

These are observations of the legacy requests and responses, not target run results. The spec checks
the recorded status for all six exchanges and independently checks the target JSON for successful
list/details cases using the fixed fixture. The approved status-only replay does not compare the
legacy HTML bodies or media types.

## Approved customer behavior

- `GET /api/books` returns a bare JSON array of active books, in ascending SQL Server title order;
  for equal titles under the database's default `SQL_Latin1_General_CP1_CI_AS` collation, sort by
  ascending id. The collation is case-insensitive and accent-sensitive. The chosen fixture makes
  both the case tie and accent distinction explicit. No legacy tie ordering is claimed.
- An empty active set returns `200 []` under ruling #23. It is intentionally `no_spec` in BCR-101:
  the HTTP adapter resets one fixed dataset per case. Per the operator's decision on #34 and the
  acceptance criterion recorded on BCR-102 (#35), BCR-102 must prove `200 []` with an isolated
  SQL Server integration test.
- `GET /api/books/{id:int}` returns matching active or inactive books; a missing integer id returns
  404 with an empty body. Non-integer paths do not match this route.
- Successful JSON contains exactly `id`, `title`, `author`, `isbn`, `publishedYear`, `isActive`,
  and `createdDate`, with camelCase names. Nullable values are serialized as explicit `null`.
  `createdDate` uses ISO 8601 and preserves the `DateTime` kind without timezone conversion. These
  JSON decisions are from ruling #23, not legacy JSON observations.
- Display-only User-Agent and last-updated UI values are not part of this JSON contract (#23); their
  UI fate remains with #17 and #19 respectively.

## Existing source-test inventory

- `Index_filters_inactive_books_sorts_titles_and_shows_user_agent` asserts six active rows, title
  order, Matrix absent, and the User-Agent display.
- `Missing_records_return_404` asserts Details/Edit/Delete return 404 for id `2147483647`.
- `Imported_record_keeps_identity_nulls_and_full_creation_timestamp_when_edited` asserts an
  inactive imported record can be addressed by Details and that null ISBN/PublishedYear and the
  creation timestamp survive editing.

## Remaining evidence limits

- No empty-active-set Windows recording exists; its target result is established by ruling #23 and
  must be exercised by BCR-102's SQL Server integration test, not inferred from this fixed fixture.
- Recordings use legacy HTML. Successful target JSON fields, explicit nulls, and date format are
  specified by ruling #23; replay status alone does not compare those JSON values to legacy output.
- The legacy recording's ids 1 and 7 are request inputs, not identity guarantees. The spec maps those
  recorded exchanges to target fixture ids 101 and 106.
