# BookCatalog data slice — acceptance evidence

- Audit ticket: [#318](https://github.com/martins-vds/ai-factory-dotnet-target/issues/318); planned tickets: BCD-101, BCD-102 and BCD-103.
- Audited commit: `f35705ebc7fe59f423a3667081564c4fb0ae0556`; source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`.
- This is a capability audit, not human sign-off or approval to close the epic.

## Gates

[AFS acceptance gates run 52735986633, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/52735986633) completed successfully on the audited commit. The downloaded evidence passed `afs-acceptance verify` for that commit, run and attempt. Its unchanged result is [archived](../acceptance-runs/52735986633-1.json); its original journal rows are in the [ticket journal](../runs/bookcatalog-data.md). The artifact `afs-acceptance-f35705ebc7fe59f423a3667081564c4fb0ae0556-52735986633-1` expires 2027-01-29 11:36:23 UTC.

| Gate | Verified result |
|---|---|
| Source and target graphs, build, idiom, tests | Passed |
| Customer spec | 73 cases, 0 failed, 0 pending |
| CRAP | Passed; 0 over threshold |
| Full mutation | `score=0.863 threshold=0.8 killed=202 survived=32 files=11 base=all` |

The source graph freshness and source graph gate also passed in this session. The run's target graph was built and gated for the audited commit. The committed target graph in the later checkout is stale and was not used as acceptance evidence. An independent deterministic working-tree target graph gate passed as a check, not as evidence for the acceptance run.

## Characterization and reconciliation

The [source model](https://github.com/microsoft/dotnet-modernization-for-beginners/blob/b5a660551c75405a0a1e5ac7e7cdc06379b429c8/shared-legacy-app/src/BookCatalog.Web/Models/Book.cs#L8-L28) has the seven mapped fields. The [mapping](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/.migration/data/mapping.yaml) preserves their names and IDs, converts `IsActive` to bool, and declares no references. The [operator's ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/246#issuecomment-8203525745) requires an operator-invoked load, unchanged timestamps, identity preservation and an already-provisioned schema.

The [Migrator reconciliation](../data/BCD-102.md) and [Verifier reconciliation](../data/BCD-102.verifier.md) each report `Books` 7 / 7, matching checksums, no problems, and `mismatched_tables=0`. Both report snapshot fingerprint `c64c82b6caa005dbf68d6815daaabbd415b5a0f0d09677d603d0a0dbd1816ea3`, identical to the [profile pin](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/.migration/profile.yaml). The pinned snapshot is the seeded legacy LocalDB stand-in, not a production cutover snapshot; its [owner's decision](https://github.com/martins-vds/ai-factory-dotnet-target/issues/245#issuecomment-8203500175) records its provenance and retention. The two protected transfer cases use independent synthetic data and exercise load/export and repeated load; the verified full spec passed them.

## Capability coverage

One slice ledger capability was checked: [`catalog.books-data`](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/.migration/ledger/catalog.books-data.yaml). The accepted graph shows the load command writes and the export command reads the sole reached data node, `Book`. The source details endpoint reaches its `Book` data node; the accepted target graph connects `GET /api/books/{id}` through `BooksFunctions.GetBook` and `BookQueries.FindAsync` to `Book`.

The [transfer](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/src/BookCatalog.DataTransfer/BooksTransfer.cs#L11-L78) validates its inputs, transactionally replaces `[dbo].[Books]`, preserves explicit IDs, reseeds, and reads all seven fields back. The [versioned schema](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/database/migrations/0001-books.up.sql#L1-L10) creates that table. The transfer and [Functions host](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/src/BookCatalog.Functions/Program.cs#L8-L14) use the same named connection setting; [details](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/src/BookCatalog.Functions/BooksFunctions.cs#L15-L22) queries by ID, including inactive rows. This establishes the connected path when the operator selects the same database. The reviewed evidence does not include one test that loads a snapshot and then calls the HTTP endpoint; the transfer and query boundaries are exercised separately.

The lack of startup loading is the approved operator-only design, not an integration gap ([#214](https://github.com/martins-vds/ai-factory-dotnet-target/issues/214#issuecomment-8166715148), [#246](https://github.com/martins-vds/ai-factory-dotnet-target/issues/246#issuecomment-8203525745)). The separate `catalog.localdb` integration entry is not claimed complete by this transfer. The legacy time-zone research [#274](https://github.com/martins-vds/ai-factory-dotnet-target/issues/274) is out of scope; `CreatedDate` is copied unchanged under #246.

No missing, misplaced, broken-flow, integration or untested capability gap was established in this slice. The Verifier's minor finding remains: [mapping validation](https://github.com/martins-vds/ai-factory-dotnet-target/blob/f35705ebc7fe59f423a3667081564c4fb0ae0556/src/BookCatalog.DataTransfer/TransferMapping.cs#L20) has surviving mutants for some unapproved table names, keys and extra fields ([mutants](../mutants/308.md)); these indicate missing validation tests, not a demonstrated transfer defect.

## Spec mutation

[Spec mutation report run 52755342409, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/52755342409) completed on the audited commit. Its artifact reports `AFS-RESULT gate=spec-mutation score=0.750 killed=15 survived=5 files=11 base=all`. This is a report, not a gate; it sampled 20 of 135 mutants. The artifact lists these five survivors:

- `src/BookCatalog.DataTransfer/SnapshotReader.cs:65 String`: `"y"` → `""`
- `src/BookCatalog.DataTransfer/TransferCommand.cs:20 String`: `"export"` → `""`
- `src/BookCatalog.DataTransfer/TransferCommand.cs:38 Boolean`: `false` → `true`
- `src/BookCatalog.DataTransfer/TransferCommand.cs:67 String`: `"manifest.json"` → `""`
- `src/BookCatalog.DataTransfer/TransferMapping.cs:23 Logical`: `||` → `&&`

## Ticket reconciliation and human check

The operator-supplied [reconciliation](../ticket-reconciliation/211.yaml), merged in [#313](https://github.com/martins-vds/ai-factory-dotnet-target/pull/313), was reviewed, not regenerated. Its ten completed entries identify landed work or continuations and their role returns; #311 is retained open for this audit. The continuation #314 was created after that reconciliation and is not represented in its snapshot. The operator's side-by-side human comparison is requested; it has not been performed here. The accepted run's `exchanges/spec-*.json` files are available on its `afs/acceptance/52735986633-1` evidence branch for that comparison.
