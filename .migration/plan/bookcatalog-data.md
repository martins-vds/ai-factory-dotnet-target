# BookCatalog data-transfer slice

Parent decision map: [#211](https://github.com/martins-vds/ai-factory-dotnet-target/issues/211).
Plan tickets: `.migration/plan/bookcatalog-data.tickets.yaml`. Source and target graph anchors:
`.migration/slices/bookcatalog-data.yaml`.

## Slice outcome

Transfer the pinned legacy LocalDB `Books` table into the target SQL Server schema, after the
reviewed, versioned schema migration scripts supplied by BCD-103 under #214 have provisioned it.
Each script has a corresponding rollback; the operator or deploy pipeline applies the scripts.
The operator runs the transfer
explicitly; no schema or data work happens at application startup. The pipeline is reproducible:
validate the snapshot, map source to target, load idempotently, export the target table, and
reconcile the export against the snapshot.

The source anchor is legacy `GET /Books/Details/{id}`, which reaches the `Book` table in the
committed source graph and exposes even inactive rows. The target anchors are the planned
`bookcatalog-data-load` and `bookcatalog-data-export` commands. They are intentionally commands,
not new HTTP endpoints or startup hooks.

## Binding data rulings

- Snapshot source is the seeded legacy LocalDB artifact from run [52466244577](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/52466244577).
  Pin: `sha256:d5b24b7736d1082169c97898278f21314392ea2c8ea8007814f3ebe8f19db90a`.
  The artifact contains one `Books` table and 7 rows. Use this exact run and verify this digest;
  never silently substitute the newest snapshot. If it is unavailable or its digest differs, stop
  for the snapshot owner to refresh and re-pin it.
- #246 rules a one-to-one mapping for all `Books` columns, source `Books` to target `Books`.
  Preserve `Id` values using identity insert and reseed past the highest imported id. Map
  `Title`, `Author`, `ISBN`, `PublishedYear`, `IsActive`, and `CreatedDate` as ruled. NULL remains
  distinct from empty string; `IsActive` maps to bool.
- **Copy `CreatedDate` unchanged; do not convert time zones or normalize timestamps.** This uses
  the detailed #246 ruling; an earlier UTC phrasing is superseded. Open research #274 about the
  legacy server time zone is non-blocking and does not authorize conversion work.
- There are no foreign keys or references; mapping `refs` is empty. Run the reconciliation RI
  check nevertheless; it should pass trivially.
- Check the snapshot manifest before load, then reconcile all 7 rows and checksums over every
  mapped column, recording the snapshot digest and generated reconciliation report.
- `catalog.books-data` is the `kind: data` capability for the Books table transfer, created by
  BCD-101 with `status: pending`, `verification: pending` and `slice: bookcatalog-data`. BCD-102
  marks it `migrated` with `verification: differential` and the pinned reconciliation report
  only after the transfer and reconciliation pass. `catalog.localdb` remains a separate
  `kind: integration` capability; its in-progress state is not transfer proof. The existing
  `catalog.book-entity` entry continues to describe the Book model/validation.
- #212 authorizes moving the snapshotted data; #214 requires reviewed, versioned schema scripts
  and operator-owned application. #247 has a human “not required” ruling for production cutover,
  rollback runbook, write freeze, and switchover, although the issue remains open. Do not change
  its state or add cutover work.

## Tickets, blockers, and verification

Execution order is BCD-101, BCD-103, then BCD-102. BCD-103 has no prerequisite; the
order does not make BCD-101 a blocker for it.

1. **[BCD-101 (#275)](https://github.com/martins-vds/ai-factory-dotnet-target/issues/275) — afs-characterizer: Specify the pinned Book data transfer.**
   No blockers. Create `.migration/ledger/catalog.books-data.yaml` as described above and write the
   customer spec and characterization evidence for `catalog.books-data`. Keep its status and
   verification pending until BCD-102 proves the transfer.
   Keep source observations, snapshot facts, and ruling-derived expectations distinct. The spec
   covers the exact 7-row snapshot, all mapped fields, nullability, boolean conversion, preserved
   keys, unchanged `CreatedDate`, idempotent repeat, and trivial RI. Expected verification:
   `afs-spec check --require`; its fixtures are small committed test data, never the pinned
   artifact.
2. **[BCD-103 (#277)](https://github.com/martins-vds/ai-factory-dotnet-target/issues/277) — afs-migrator: Version the Books schema and rollback.**
   No blockers. Supply reviewed, versioned SQL Server schema scripts for the Books table matching
   `src/BookCatalog.Functions/Book.cs` and its EF Core mapping, with a corresponding rollback for
   every forward script. The operator or deploy pipeline applies and rolls back these scripts;
   the application never creates, alters, or drops schema at startup. Its complete write scope is:
   - `database/migrations/0001-books.up.sql`
   - `database/migrations/0001-books.down.sql`
   - `tests/BookCatalog.Functions.Tests/BooksSchemaMigrationTests.cs`

   Add a test run by the normal `dotnet test` gate against the gates' real SQL Server service,
   using a disposable test database: apply up, verify the Books schema against `Book.cs` and
   the EF Core mapping (columns, types, nullability, identity/key, lengths, and other mapped
   details), apply down and verify the Books table no longer exists, then apply up again and
   verify the schema again. Run the test through `afs-run`; never run rollback on production.
   This prerequisite does not transfer or reconcile data, and does not change ledger fates.
3. **[BCD-102 (#276)](https://github.com/martins-vds/ai-factory-dotnet-target/issues/276) — afs-migrator (data): Load and reconcile the pinned Books snapshot.**
   Blocked by BCD-101 and BCD-103. Deliver the mapping, target-side `data.load` and `data.export` commands,
   tests, and reconciliation evidence. The ticket's complete write scope is in the YAML file.
   Expected verification: test the loader with committed fixture data (not the fetched snapshot);
   validate the exact pinned manifest with `data_reconcile.py snapshot`; run the load only after
   the reviewed schema scripts; export target rows; reconcile with `data_reconcile.py reconcile`.
   Through `afs-run`, prove idempotency, 7 = 7 rows, checksums for all seven mapped columns,
   preserved keys and trivial RI. Commit the report under
   `.migration/evidence/data/BCD-102.md` with the exact source digest; do not commit source or
   target CSVs. Update `catalog.books-data` to `migrated` / `differential` only on passing evidence,
   citing that pinned reconciliation report and the invariant tests. BCD-102 may update
   `catalog.localdb` notes, but must not use that integration entry as the transfer proof or
   change its status or verification on the strength of the transfer alone.
   No application-startup loading or cutover is included.

## Graph check and technical note

The source graph gate passes with `endpoint=GET /Books/Details/{id}` reaching the `Book` table.
The current target graph is from an earlier commit and contains no data-transfer commands. The
working-tree target gate must be rerun after implementation. The profile's present data-mapping
graph enrichment recognizes Django `manage.py` commands, not .NET CLI command lines; the planned
commands are correctly anchored but may expose a **target graph enricher gap**, not a source
mis-anchor. The Migrator must run the deterministic target graph gate and return this specific
gap to the Program Orchestrator if the new commands do not reach the mapped table. Do not claim
graph acceptance based on the stale committed target graph.

## Scope and ledger accounting

This slice owns the proposed `catalog.books-data` capability for the one-time Books transfer;
BCD-101 creates its ledger entry and BCD-102 proves it. `catalog.localdb` remains the separate
integration capability, and `catalog.book-entity` remains the separate shared Book model
capability. No other ledger capability is deferred by this plan. The file
`.migration/ledger/catalog.localdb.yaml` is shared with the already-planned read and write slices;
all three plan files record that cross-slice file. No capability is unmapped or proposed for
deferral.

Open tracker states are intentionally left alone: #247 remains open despite its “not required”
decision comment, and #274 remains open research but does not block this slice.

## REF-20270101-BOOKCATALOG-DATA: Move src/BookCatalog.DataTransfer/BooksTransfer.cs's private static methods into their own class, preserving behaviour

**Role:** `afs-migrator`, ticket `REF-20270101-BOOKCATALOG-DATA`: **restructure `src/BookCatalog.DataTransfer/BooksTransfer.cs` without changing what it does** (ADR-0072, a periodic refactor of the `bookcatalog-data` slice).

`src/BookCatalog.DataTransfer/BooksTransfer.cs` keeps 2 private static methods: `InsertAsync`, `ExecuteAsync`. Move them into a new `internal static class` in `src/BookCatalog.DataTransfer/` and the same namespace, as `internal static` methods named for what they do, and have the code that used them call them there. Leave instance methods where they are. Every page, response, command output and stored value stays exactly as it is.

**Tests are the safety net, not part of the job.** Change an existing test only if the restructuring itself makes it fail, and for every test you change say why in your return's `notes`. Don't keep aliases or wrappers so the old private names still work. The tests you had to change are this ticket's measurement: each one knows how the code is built, not what it does.

Load `afs-migration-contract` and run `afs-setup-check` first. Run every gate through `afs-run`: build, behaviour, spec, idiom, CRAP, mutation on the changed code, regression. Commit your return `.migration/returns/REF-20270101-BOOKCATALOG-DATA.afs-migrator.yaml`, or a handoff.
