# Run journal: acceptance-bookcatalog-write-70

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-26T00:06:40+00:00 | runtime | 0 | 0.05 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-26T00:06:40+00:00 | harness-integrity | 0 | 0.05 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `392c7284c38b98b8` |  |  |
| 2026-12-26T00:06:40+00:00 | services | 0 | 0.09 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-26T00:06:40+00:00 | graph-freshness | 0 | 0.05 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `ccfe94c422574ce7` |  |  |
| 2026-12-26T00:06:41+00:00 | graph-source | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `f20f44eca8b0e192` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-26T00:06:41+00:00 | graph-target | 0 | 0.12 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `b16408a8dacddb28` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=49 |
| 2026-12-26T00:06:49+00:00 | build-0 | 0 | 8.04 | `bash -c 'dotnet build --nologo'` | `f791fd8343bb55f7` |  |  |
| 2026-12-26T00:06:57+00:00 | idiom-0 | 0 | 7.97 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-26T00:07:26+00:00 | tests-0 | 0 | 28.9 | `bash -c 'dotnet test --nologo'` | `b12a34d19c50e325` | Passed!  - Failed:     0, Passed:    85, Skipped:     0, Total:    85, Duration: 25 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-26T00:16:44+00:00 | spec-0 | 0 | 558.09 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `6b79fa3685dda72d` | AFS-RESULT gate=spec cases=69 failed=0 pending=0 | gate=spec cases=69 failed=0 pending=0 |
| 2026-12-26T00:16:46+00:00 | crap-0 | 0 | 2.22 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-26T00:21:31+00:00 | mutation_full-0 | 0 | 284.53 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `07dc1ee14ef7ec37` |  | gate=mutation score=0.957 threshold=0.8 killed=45 survived=2 files=7 base=all |
