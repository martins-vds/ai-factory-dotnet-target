# BookCatalog write slice - acceptance evidence

- Slice: #70; acceptance: #164; audited commit: `2b175dd8ba4e654577a7611183a50982ee4434e3`.
- [Acceptance run 51942404610, attempt 1](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/51942404610/attempts/1); [exchanges](https://github.com/martins-vds/ai-factory-dotnet-target/blob/afs/acceptance/51942404610-1/exchanges/spec-0.json). Artifact retention through 2027-01-25T12:03:17Z.
- [Auditor PR #197](https://github.com/martins-vds/ai-factory-dotnet-target/pull/197): complete, 10 capabilities checked, no unresolved coverage gaps. Its review is separate from acceptance-PR approval.
- [Ticket reconciliation](../ticket-reconciliation/70.yaml): 32 descendants, including 23 completed as if this acceptance PR lands, seven superseded, one withdrawn and one human-check. Before that landing, #164 remains open.
- Machine result: [51942404610-1.json](../acceptance-runs/51942404610-1.json); [run journal](../runs/acceptance-bookcatalog-write-70.md).

## Gates

The independently verified run records exit 0 for each gate:

| Gate | Command | Result |
|---|---|---|
| Runtime, harness integrity, services | `check_runtime.py`, `check_installed.py`, `afs-services check` | Passed |
| Graph freshness and ownership | `check_graph_fresh.py --require source,target`, `graph_gate.py --side source --require-graph`, `graph_gate.py --side target --require-graph --enforce-ownership` | Passed; target 5/5 entry points reach data |
| Build | `dotnet build --nologo` | Passed |
| Idiom | `dotnet format --verify-no-changes` | Passed |
| Tests | `dotnet test --nologo` | 85 passed |
| Customer specs | `python .migration/harness/tools/afs-spec run` | 71 cases, 0 failed, 0 pending |
| CRAP | `crap4csharp --changed --crap-threshold 30` | Passed |
| Full mutation | `python .migration/harness/tools/afs-mutation --all` | 0.957, threshold 0.8; 45 killed, 2 survived, base=all |

## Characterization and mutation

Tier B characterization and the JSON API rulings are recorded in [characterization.md](characterization.md). The verified HTTP spec exchanges include create/edit GET read-backs; the Auditor independently checked the graph, behavior, tests and approved divergences in [PR #197](https://github.com/martins-vds/ai-factory-dotnet-target/pull/197).

The [full-mutation survivor report](../mutants/acceptance-bookcatalog-write-70.md) records two survivors: an internal exception message and the `ValidationProblemDetails.Status` body property. The Auditor found neither established a gap at the ruled HTTP boundary. `spec_mutation_score: n/a` (not measured): `reason=no-runner-for-language`, as recorded in the [Auditor's journal](https://github.com/martins-vds/ai-factory-dotnet-target/blob/auditor/164-51942404610-independent/.migration/evidence/runs/164.md). This is not a numeric score or an acceptance gap.

## Capability coverage

| Capability | Disposition and evidence |
|---|---|
| `books.create` | Migrated; Create function, mutation service, tests and spec exchanges |
| `books.edit` | Migrated; Edit function, mutation service, tests and read-back exchanges |
| `books.delete` | Migrated; Delete function, mutation service, tests and spec exchanges |
| `catalog.book-mutations` | Migrated; SQL-backed mutation service and persistence tests |
| `books.create.get` | Deferred by #89, legacy form GET |
| `books.create.screen` | Deferred by #89, legacy screen |
| `books.edit.get` | Deferred by #89, legacy form GET |
| `books.edit.screen` | Deferred by #89, legacy screen |
| `books.delete.get` | Deferred by #89, legacy confirmation GET |
| `books.delete.screen` | Deferred by #89, legacy screen |

## Human check

The operator completed and passed #163, including the comparison against this exact run in [comment 8092858768](https://github.com/martins-vds/ai-factory-dotnet-target/issues/163#issuecomment-8092858768), following [comment 8089052991](https://github.com/martins-vds/ai-factory-dotnet-target/issues/163#issuecomment-8089052991). The acceptance PR still requires the approver's separate review; this report is not an approval.
