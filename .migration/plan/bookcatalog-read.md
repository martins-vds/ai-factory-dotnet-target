# BookCatalog read slice

**Review only.** No worker tickets are published. Parent and decisions:
[#15](https://github.com/martins-vds/ai-factory-dotnet-target/issues/15).
Inputs: Analyst [PR #21](https://github.com/martins-vds/ai-factory-dotnet-target/pull/21),
Characterizer [PR #22](https://github.com/martins-vds/ai-factory-dotnet-target/pull/22),
the source graphs, `.migration/risk-map/source.md`, ledger and
`.migration/evidence/bookcatalog-read/characterization.md`. PRs #21 and #22 are merged.
Plan approval is separate from permission to publish, dispatch, accept, or deploy.

## One vertical slice

`bookcatalog-read`: legacy Index and Details → isolated Azure Functions → EF Core →
SQL Server Book data → JSON. Source and target graph anchors are in
`.migration/slices/bookcatalog-read.yaml`; the target graph removes the `:int` constraint
from its endpoint name, but the actual route must retain it.

The prior plan reported a source graph gate pass for both directed paths. Its run journal
is not present on main. The working-tree target graph check failed because `src` does
not yet exist. Target reachability and ownership are **not verified**:
rerun it after the planned app is built, before its PR and at acceptance.

- GET `/api/books`: active books in ascending title order; empty set gives `200 []`.
- GET `/api/books/{id:int}`: matching book including inactive ones; missing integer id
  gives 404. Non-integer IDs do not match this route.
- Both use `AuthorizationLevel.Function`. Ruling #23 specifies the camelCase book
  fields, explicit nulls, ISO 8601 `createdDate` retaining `DateTime` kind, a bare
  list array and an empty body on a missing-details 404. Ruling #24 specifies SQL
  Server's `SQL_Latin1_General_CP1_CI_AS` collation (case-insensitive,
  accent-sensitive) and ascending Id as a tie-break.
- The HTTP adapter resets a dedicated SQL Server test database per case. No startup
  creates, drops, or seeds production schema; no data replacement is implied.
- Exclude create/edit/delete, all UI, deployment, and production data migration.
  Legacy UI remains outside this slice. No create/edit/delete behavior is claimed.

## Reviewable work items (not published)

The exhaustive file scopes, capability associations and internal blocking edges are in
`.migration/plan/bookcatalog-read.tickets.yaml`. These are candidate future tickets,
not tracker issues. Human decision issues below are external gates, not worker tickets
and therefore are not encoded as ticket IDs in `blocked_by`.

1. **BCR-101 — Characterizer: complete read customer spec.** Use the existing spec
   as a starting point, not runtime proof, and apply the rulings in #23 and #24.
   PR #29 moved the legacy behavior and ordering cases, and the empty-set case, to
   this work item. Recording requests for legacy behavior are in
   `.migration/characterization/requests/bookcatalog-read.yaml`; they are not recordings.
   Record exact approved fields, null/date representation, ordering including ties,
   inactive details, missing IDs and the empty set; make each case executable with the
   actual reset mechanism. Existing cases use source seed positions as IDs, not observed
   identities: establish deterministic fixture IDs explicitly, not as a legacy claim.
   The current adapter has a single reset command before *every* case and only GET
   target routes: the deferred empty-active-set case cannot be assumed achievable with
   the same seven-row reset. Establish an approved executable per-case fixture strategy
   before declaring the spec ready. Add replay only if real Windows recordings exist;
   never fabricate recordings or assert a tier-C prediction is observed.
2. **BCR-102 — Migrator: SQL-backed list and details end to end.** Blocked by BCR-101
   and the human plan approval. Implement the two routes, function-key
   authorization, read-only EF Core path and explicitly isolated SQL test reset. Include
   app/host setup, dependency injection, tests, and an HTTP adapter serve/reset config;
   prove tests actually execute on SQL Server, not a substitute. Design the reset so it
   cannot run against a production database. Do not initialize schema or seed on a cold
   start. If a separate reset command is exposed as a graph entry point, stop for a
   reviewed slice/ticket scope amendment and add its exact ownership anchor. Rebuild the
   deterministic target graph after implementation. File scopes are bounded to this one
   app and its tests; split and reapprove if they exceed the 0.45 working budget.

The source risk map has no method over CRAP 30; Index is CRAP 2 and Details 6
(no coverage input). No separate hot-spot design ticket is justified. No data migration
ticket is authorized: fixture reset is not a snapshot, loader, or reconciliation.

## Capability accounting

This table proposes scope; it does not change ledger status or grant approval. Shared
entries encompass more than the read subset and must not be marked fully migrated on
the strength of this slice alone.

| Ledger capability | Treatment |
|---|---|
| `books.list`, `books.details` | BCR-101 → BCR-102, subject to decisions below. |
| `catalog.book-entity` | Read fields/nulls in BCR-101 → BCR-102; propose deferring write validation/defaults to write slice. |
| `catalog.routing` | Two GET routes in BCR-101 → BCR-102; propose deferring other MVC routes. |
| `catalog.request-data-chain`, `catalog.localdb` | BCR-102 read-path replacement and real SQL test; production data fate remains a separate human decision. |
| `catalog.sample-seed-data` | BCR-102 isolated fixtures only; production seeding fate deferred for human decision. |
| `catalog.startup-wiring` | BCR-102 read host wiring only; MVC filters, startup/data lifecycle deferred for human decision. |
| `books.list.screen`, `books.details.screen`, `books.shared-layout` | Defer UI, per #15. |
| `books.create`, `books.edit`, `books.delete`, `books.create.screen`, `books.edit.screen`, `books.delete.screen` | Defer write flows and forms, per #15. |
| `books.list.user-agent`, `books.list.last-updated` | Propose deferring display-only behavior with UI; #23 excludes these values from JSON. Their remaining fate is subject to #17 and #19. |
| `application.errors` | Propose deferring legacy MVC error handling; exact behavior is uncharacterized and its target fate needs a human decision. |
| `catalog.startup.schema-initialization` | Propose deferring legacy destructive/reseed behavior and production lifecycle; decision #18 required, never silently reproduce or claim equivalence. |

Any deferral/replacement needs an explicit human decision in its ledger entry. For
partially mapped entries, decide and record their remainder separately before any
full-capability acceptance. #15 scopes out UI and writes but does not settle every
shared capability's production fate.

## Gates and acceptance

- Before implementation: approve the plan; resolve the executable fixture arrangement
  and obtain a real SQL Server environment.
  The profile says tier B, but the actual characterization is **tier C** (Windows
  legacy runtime and SQL unavailable). Approval must explicitly acknowledge this
  evidence limitation; seek tier A recordings or a real tier B seam when available.
  #15 mentions replaying recordings, but none exist: that requirement remains unmet
  unless the operator explicitly decides how to proceed. No equivalence claim follows
  from source-derived examples.
- Characterizer: `afs-spec check --require`; ensure contract assertions check actual
  values/order and JSON structure rather than just text containment or `json: {}`.
  Check all fixture variants, no hidden write endpoint, and real/function-host auth.
- Each implementation PR: `afs-gates --ticket <id>` through the harness, including
  profile build, format, nonempty tests, CRAP ≤30, changed-code mutation ≥0.8;
  run required spec and source/working-tree target graph gates through `afs-run`.
  Independently verify the function-key protection in an environment that enforces it:
  a local host bypassing keys is not evidence.
- Acceptance: `afs-acceptance` on the exact candidate commit with full mutation ≥0.8,
  source and target graphs and target entry-point ownership; independent Auditor
  validates every scoped rule and ledger fate, and the human signs off the two flows,
  remaining deferrals, and tier limitation. Run the spec against actual SQL Server.
  Acceptance cannot pass with unavailable services, unresolved applicable quirks, or
  unsupported source-runtime/recording claims.

## Human gates and open decisions

1. Approve this plan and granularity.
2. Apply the rulings in [#23](https://github.com/martins-vds/ai-factory-dotnet-target/issues/23)
   and [#24](https://github.com/martins-vds/ai-factory-dotnet-target/issues/24)
   to the spec and implementation; both are resolved.
3. Decide [#17](https://github.com/martins-vds/ai-factory-dotnet-target/issues/17)
   User-Agent and [#19](https://github.com/martins-vds/ai-factory-dotnet-target/issues/19)
   request timestamp: decide their fate outside JSON. They block the affected behavior,
   not unrelated read work. Decide [#18](https://github.com/martins-vds/ai-factory-dotnet-target/issues/18)
   startup/data-loss behavior before claiming its replacement or production readiness.
4. Approve the specific deferred/shared ledger remainders and uncharacterized errors;
   decide whether real legacy data must be migrated and, if so, commission a separate
   snapshot/mapping/loader/reconciliation plan before any data-dependent cutover.
5. Provide an executable real SQL Server/Functions host and decide how to obtain legacy
   recordings or accept the tier-C limitation. Resolve the empty-list case under the
   per-case HTTP reset without adding an unapproved write endpoint.
