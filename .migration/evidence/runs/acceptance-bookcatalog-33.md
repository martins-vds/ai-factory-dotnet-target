# Run journal: acceptance-bookcatalog-33

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-23T23:28:35+00:00 | spec-mutation | 0 | 0.06 | `python .migration/harness/tools/afs-mutation --all --spec` | `5b4f6f4af41acc6a` |  | gate=spec-mutation score=n/a reason=no-runner-for-language files=4 base=all |
| 2026-12-23T23:32:35+00:00 | reconcile-epic | 1 | 32.79 | `python .migration/harness/tools/reconcile_epic.py --repo martins-vds/ai-factory-dotnet-target --epic 33` | `a3dcb7e3180d4a86` |  | gate=reconcile-epic epic=33 issues=2 needs_review=1 |
| 2026-12-23T22:54:12+00:00 | runtime | 0 | 0.04 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-23T22:54:12+00:00 | harness-integrity | 0 | 0.05 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `9d2ec3210f17f1fb` |  |  |
| 2026-12-23T22:54:12+00:00 | services | 0 | 0.09 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-23T22:54:12+00:00 | graph-freshness | 0 | 0.04 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `beab4abbe783fa24` |  |  |
| 2026-12-23T22:54:13+00:00 | graph-source | 0 | 0.1 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `604625df037e5302` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-23T22:54:13+00:00 | graph-target | 0 | 0.1 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `57303ce02394ad58` |  | gate=graph side=target verdict=pass failures=0 entry_points=2 reaching_data=2 enriched_edges=12 |
| 2026-12-23T22:54:22+00:00 | build-0 | 0 | 9.21 | `bash -c 'dotnet build --nologo'` | `47be413cdd21a9c9` |  |  |
| 2026-12-23T22:54:30+00:00 | idiom-0 | 0 | 8.2 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-23T22:54:40+00:00 | tests-0 | 0 | 9.75 | `bash -c 'dotnet test --nologo'` | `742d953538d9b78d` | Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 6 s - BookCatalog.Functions.Tests.dll ( |  |
| 2026-12-23T22:55:13+00:00 | spec-0 | 0 | 32.68 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `8fb21f6b52d69e45` | AFS-RESULT gate=spec cases=7 failed=0 pending=0 | gate=spec cases=7 failed=0 pending=0 |
| 2026-12-23T22:55:14+00:00 | crap-0 | 0 | 1.1 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-23T22:56:08+00:00 | mutation_full-0 | 0 | 53.75 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `261365bc4c051635` |  | gate=mutation score=1.000 threshold=0.8 killed=7 survived=0 files=4 base=all |
| 2026-12-23T23:34:19+00:00 | reconciliation-guard | 1 | 3.23 | `python .migration/harness/tools/ticket_guard.py --repo martins-vds/ai-factory-dotnet-target --reconcile-epic 33` | `91f1e707c306bc2a` | ::error::missing reconciliation evidence '.migration/evidence/ticket-reconciliation/33.yaml' | gate=ticket-reconciliation epic=33 verdict=fail tickets=2 failures=3 |
| 2026-12-23T23:35:40+00:00 | state-validation | 0 | 0.91 | `python .migration/harness/tools/validate.py .migration` | `0c2393de7d741b72` |  |  |
| 2026-12-23T23:35:40+00:00 | plan-validation | 0 | 0.08 | `python .migration/harness/tools/check_plan.py .migration` | `306a3d46818a12b5` |  |  |
| 2026-12-23T23:36:18+00:00 | final-state-validation | 0 | 1.18 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:36:55+00:00 | preflight | 0 | 5.61 | `python .migration/harness/tools/afs-preflight --base origin/main` | `b80f4a2ae8ebe720` | AFS-RESULT check=preflight base=origin/main failed=0 | check=preflight base=origin/main failed=0 |
| 2026-12-23T23:37:08+00:00 | reconciliation-guard | 1 | 5.11 | `python .migration/harness/tools/ticket_guard.py --repo martins-vds/ai-factory-dotnet-target --reconcile-epic 33` | `7ebe0731532bd490` | ::error::#34: Characterizer return does not show all characterization cases passing; a stacked spec counts only with a p | gate=ticket-reconciliation epic=33 verdict=fail tickets=2 failures=1 |
| 2026-12-23T23:37:16+00:00 | final-validation | 0 | 1.01 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:37:22+00:00 | preflight | 1 | 5.67 | `python .migration/harness/tools/afs-preflight --base origin/main` | `c82a588f19ce5bb0` | preflight: session-records failed; CI will fail the same way. Fix them before you push. | check=preflight base=origin/main failed=1 failing=session-records |
| 2026-12-23T23:37:59+00:00 | preflight-final | 0 | 5.67 | `python .migration/harness/tools/afs-preflight --base origin/main` | `b80f4a2ae8ebe720` | AFS-RESULT check=preflight base=origin/main failed=0 | check=preflight base=origin/main failed=0 |
| 2026-12-23T23:38:06+00:00 | final-validation | 0 | 1.0 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:38:06+00:00 | final-plan-check | 0 | 0.07 | `python .migration/harness/tools/check_plan.py .migration` | `306a3d46818a12b5` |  |  |
| 2026-12-23T23:38:21+00:00 | return-validation | 0 | 0.91 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:38:27+00:00 | preflight-after-pr | 0 | 5.6 | `python .migration/harness/tools/afs-preflight --base origin/main` | `b80f4a2ae8ebe720` | AFS-RESULT check=preflight base=origin/main failed=0 | check=preflight base=origin/main failed=0 |
| 2026-12-23T23:42:14+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-23T23:42:53+00:00 | rulings-ledger-validation | 1 | 0.95 | `python .migration/harness/tools/validate.py .migration` | `a094e9cbc314c623` | 40 file(s) checked, 1 error(s) |  |
| 2026-12-23T23:42:58+00:00 | rulings-ledger-validation-retry | 0 | 0.97 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:45:12+00:00 | rulings-final-validation | 0 | 0.91 | `python .migration/harness/tools/validate.py .migration` | `2603f4f43ecc65f7` |  |  |
| 2026-12-23T23:45:20+00:00 | rulings-final-preflight | 0 | 8.66 | `python .migration/harness/tools/afs-preflight --base origin/main` | `b80f4a2ae8ebe720` | AFS-RESULT check=preflight base=origin/main failed=0 | check=preflight base=origin/main failed=0 |
