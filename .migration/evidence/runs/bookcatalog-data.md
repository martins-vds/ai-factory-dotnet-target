# Run journal: bookcatalog-data

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-30T11:40:15+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-30T12:11:25+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-30T12:11:59+00:00 | source-graph-gate | 0 | 0.15 | `python .migration/harness/tools/graph_gate.py --side source` | `554af5a4d5a4eddb` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-30T11:07:06+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-30T11:07:06+00:00 | harness-integrity | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `8e282860ce8635b0` |  |  |
| 2026-12-30T11:07:06+00:00 | services | 0 | 0.15 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-30T11:07:06+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `f4b1bb478d387179` |  |  |
| 2026-12-30T11:07:07+00:00 | graph-source | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `554af5a4d5a4eddb` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-30T11:07:07+00:00 | graph-target | 0 | 0.21 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `20bd64d2ef5789b0` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=72 |
| 2026-12-30T11:07:20+00:00 | build-0 | 0 | 13.28 | `bash -c 'dotnet build --nologo'` | `22c78a9903ac2567` |  |  |
| 2026-12-30T11:07:33+00:00 | idiom-0 | 0 | 12.38 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-30T11:09:20+00:00 | tests-0 | 0 | 107.0 | `bash -c 'dotnet test --nologo'` | `0188ee8ae4a82f3c` | Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 1 m 15 s - BookCatalog.DataTransfer.Tes |  |
| 2026-12-30T11:19:41+00:00 | spec-0 | 0 | 621.11 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `57d261026f71e1c9` | AFS-RESULT gate=spec cases=73 failed=0 pending=0 | gate=spec cases=73 failed=0 pending=0 |
| 2026-12-30T11:20:49+00:00 | crap-0 | 0 | 68.29 | `bash -c 'python .migration/harness/tools/afs-crap'` | `9ee3bdd09795cba5` | Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 8 s - BookCatalog.DataTransfer.Tests.dl | gate=crap verdict=pass projects=2 files=13 over=0 errors=0 threshold=30 base=all |
| 2026-12-30T11:36:23+00:00 | mutation_full-0 | 0 | 933.06 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `d42dc327bf8b2127` |  | gate=mutation score=0.863 threshold=0.8 killed=202 survived=32 files=11 base=all |
| 2026-12-30T12:14:08+00:00 | auditor-target-graph | 0 | 1.69 | `python .migration/harness/tools/afs-understand --side target --deterministic --working-tree --gate` | `7859d8260f90f407` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=72 |
| 2026-12-30T14:12:28+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-30T14:12:43+00:00 | source-graph-fresh | 0 | 0.05 | `python .migration/harness/tools/check_graph_fresh.py --require source` | `612ec650a652b343` |  |  |
| 2026-12-30T14:12:43+00:00 | source-graph-gate | 0 | 0.1 | `python .migration/harness/tools/graph_gate.py --side source` | `554af5a4d5a4eddb` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-30T14:13:58+00:00 | preflight | 0 | 7.89 | `python .migration/harness/tools/afs-preflight --base origin/copilot/bookcatalog-data-accept-slice` | `f3029433c17b4cda` | AFS-RESULT check=preflight base=origin/copilot/bookcatalog-data-accept-slice failed=0 | check=preflight base=origin/copilot/bookcatalog-data-accept-slice failed=0 |
