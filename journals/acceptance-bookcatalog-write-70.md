# Run journal: acceptance-bookcatalog-write-70

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-26T08:03:28+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-26T08:03:28+00:00 | harness-integrity | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `96c0d23272e36f8e` |  |  |
| 2026-12-26T08:03:28+00:00 | services | 0 | 0.11 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-26T08:03:29+00:00 | graph-freshness | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `17d9e772427897c6` |  |  |
| 2026-12-26T08:03:29+00:00 | graph-source | 0 | 0.13 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `f20f44eca8b0e192` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-26T08:03:29+00:00 | graph-target | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `8fe51c24027d1b7c` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=49 |
| 2026-12-26T08:03:39+00:00 | build-0 | 0 | 10.27 | `bash -c 'dotnet build --nologo'` | `953c5a96a406bc93` |  |  |
| 2026-12-26T08:03:50+00:00 | idiom-0 | 0 | 10.11 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-26T08:04:20+00:00 | tests-0 | 0 | 30.46 | `bash -c 'dotnet test --nologo'` | `87156540b7afce3c` | Passed!  - Failed:     0, Passed:    85, Skipped:     0, Total:    85, Duration: 26 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-26T08:14:34+00:00 | spec-0 | 0 | 613.69 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `ff0d55bb296b2d51` | AFS-RESULT gate=spec cases=71 failed=0 pending=0 | gate=spec cases=71 failed=0 pending=0 |
| 2026-12-26T08:14:36+00:00 | crap-0 | 0 | 2.43 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-26T08:20:19+00:00 | mutation_full-0 | 0 | 342.35 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `07dc1ee14ef7ec37` |  | gate=mutation score=0.957 threshold=0.8 killed=45 survived=2 files=7 base=all |
