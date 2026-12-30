# Book transfer characterization

## Snapshot observations

- The pinned source checkout is `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- GitHub Actions run [52466244577](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/52466244577) (`AFS data snapshot`, `workflow_dispatch`, `main` at `30fd43622c4e14b1b5935adc57cebf9c17545e25`) completed successfully. Its `afs-snapshot` artifact digest is `sha256:d5b24b7736d1082169c97898278f21314392ea2c8ea8007814f3ebe8f19db90a`.
- The prior snapshot validation is recorded in [the BCD-101 run journal](../runs/BCD-101.md): `data_reconcile.py snapshot .migration/data/snapshot` reported `tables=1 problems=0`. The preceding characterizer handoff records the manifest's single `Books` table with 7 rows and `Books.csv` SHA-256 `320994c3b95cdf41e8a38c347e336277174fafed37d784bfb0dc1cf74254d208`.
- The pinned source seed defines seven Books entries, six active and one inactive (`shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:30-38`). The manifest's observed seven-row count matches the seed's predicted count. No mismatch was observed.
- The source model defines `Id`, required `Title` and `Author`, nullable `ISBN` and `PublishedYear`, boolean `IsActive`, and `CreatedDate` (`shared-legacy-app/src/BookCatalog.Web/Models/Book.cs:8-28`). The constructor defaults new objects to active and assigns `DateTime.Now` (`:30-34`); the seeded dates are explicit values (`ApplicationDbContext.cs:32-38`).

## Transfer expectations from the operator ruling

These are decisions from the closed [#246 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/246#issuecomment-8203525745), not observations made by comparing target output with the snapshot:

| Target field | Source field | Ruling-derived expectation |
|---|---|---|
| `Id` | `Id` | Preserve each value; use explicit identity values and reseed beyond the highest imported ID. |
| `Title` | `Title` | Copy unchanged. |
| `Author` | `Author` | Copy unchanged. |
| `ISBN` | `ISBN` | Copy unchanged; preserve `NULL` distinctly from an empty string. |
| `PublishedYear` | `PublishedYear` | Copy unchanged, preserving `NULL`. |
| `IsActive` | `IsActive` | Convert to `bool` without changing active/inactive state. |
| `CreatedDate` | `CreatedDate` | Copy the timestamp unchanged; do not convert zones or normalize it. |

The ruling also requires idempotent loads and sets `refs` to empty because this snapshot has no foreign keys. The reconciliation RI step still runs and passes trivially. The ruling's detailed unchanged-timestamp decision supersedes the earlier UTC-normalization suggestion in the first #246 comment. The reconciliation tool's UTC timestamp comparison is not permission to transform the stored value; `CreatedDate` must remain an identity copy.

## Customer cases and independent fixture

The two cases in `books-transfer.yaml` use the committed seven-row fixture under this directory. Its values are synthetic and were chosen to exercise every mapped field, sparse nullable values, `NULL` versus empty `ISBN`, both boolean values, and timestamps with no zone marker. The fixture is not derived from or loaded from the pinned snapshot. Expected export values are the fixture values under the #246 mapping ruling; the snapshot's actual rows and digests are recorded above, not copied into the cases.

The first case checks all seven fixture rows and every mapped value, including exact IDs, null/empty distinction, boolean values, and unchanged timestamps. The fixture is a single `Books` table with no references, so a successful transfer also covers the ruling's trivial-RI case. The second loads that same fixture twice and requires the exact same seven exported rows, covering repeatability and preventing duplicate rows.

Cases call the named `bookcatalog-data-load` and `bookcatalog-data-export` commands. Their command lines are intentionally left to BCD-102 in `spec.serve.commands`; execution remains pending until that ticket provides the commands. This ticket runs the required structural spec check, not a command replay against an unimplemented transfer.
