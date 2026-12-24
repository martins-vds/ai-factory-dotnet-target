# Run journal: acceptance-bookcatalog-33

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-24T00:21:21+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-24T00:21:21+00:00 | harness-integrity | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `b5cae2c63c8f667d` |  |  |
| 2026-12-24T00:21:21+00:00 | services | 0 | 0.13 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-24T00:21:22+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `cad7f7ece15ad9af` |  |  |
| 2026-12-24T00:21:22+00:00 | graph-source | 0 | 0.16 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `604625df037e5302` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-24T00:21:22+00:00 | graph-target | 0 | 0.16 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `052bf137c0342ae6` |  | gate=graph side=target verdict=pass failures=0 entry_points=2 reaching_data=2 enriched_edges=12 |
| 2026-12-24T00:21:33+00:00 | build-0 | 0 | 10.43 | `bash -c 'dotnet build --nologo'` | `b7768c65007b2f2a` |  |  |
| 2026-12-24T00:21:44+00:00 | idiom-0 | 0 | 11.35 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-24T00:21:57+00:00 | tests-0 | 0 | 13.37 | `bash -c 'dotnet test --nologo'` | `5cf014191c81df6d` | Passed!  - Failed:     0, Passed:    22, Skipped:     0, Total:    22, Duration: 8 s - BookCatalog.Functions.Tests.dll ( |  |
| 2026-12-24T00:22:40+00:00 | spec-0 | 0 | 42.86 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `8fb21f6b52d69e45` | AFS-RESULT gate=spec cases=7 failed=0 pending=0 | gate=spec cases=7 failed=0 pending=0 |
| 2026-12-24T00:22:42+00:00 | crap-0 | 0 | 1.23 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-24T00:23:54+00:00 | mutation_full-0 | 0 | 72.34 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `261365bc4c051635` |  | gate=mutation score=1.000 threshold=0.8 killed=7 survived=0 files=4 base=all |
