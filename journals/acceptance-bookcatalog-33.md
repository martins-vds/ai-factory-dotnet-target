# Run journal: acceptance-bookcatalog-33

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-24T02:35:34+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-24T02:35:34+00:00 | harness-integrity | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `d12c0d5fa511bd00` |  |  |
| 2026-12-24T02:35:34+00:00 | services | 0 | 0.12 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-24T02:35:34+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `ae5eb896915aebe1` |  |  |
| 2026-12-24T02:35:34+00:00 | graph-source | 0 | 0.15 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `604625df037e5302` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-24T02:35:35+00:00 | graph-target | 0 | 0.15 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `2a4be336da9cfb32` |  | gate=graph side=target verdict=pass failures=0 entry_points=2 reaching_data=2 enriched_edges=12 |
| 2026-12-24T02:35:44+00:00 | build-0 | 0 | 9.62 | `bash -c 'dotnet build --nologo'` | `c6bfd683d3df5498` |  |  |
| 2026-12-24T02:35:54+00:00 | idiom-0 | 0 | 10.02 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-24T02:36:17+00:00 | tests-0 | 0 | 22.89 | `bash -c 'dotnet test --nologo'` | `eaa216c1dd45b25d` | Passed!  - Failed:     0, Passed:    25, Skipped:     0, Total:    25, Duration: 18 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-24T02:36:58+00:00 | spec-0 | 0 | 40.12 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `8fb21f6b52d69e45` | AFS-RESULT gate=spec cases=7 failed=0 pending=0 | gate=spec cases=7 failed=0 pending=0 |
| 2026-12-24T02:36:59+00:00 | crap-0 | 0 | 1.3 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-24T02:38:55+00:00 | mutation_full-0 | 0 | 115.93 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `261365bc4c051635` |  | gate=mutation score=1.000 threshold=0.8 killed=7 survived=0 files=4 base=all |
