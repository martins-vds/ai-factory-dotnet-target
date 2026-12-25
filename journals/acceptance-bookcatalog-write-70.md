# Run journal: acceptance-bookcatalog-write-70

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-25T21:00:06+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-25T21:00:06+00:00 | harness-integrity | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `f27b538d4f4f9c7b` |  |  |
| 2026-12-25T21:00:06+00:00 | services | 0 | 0.13 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-25T21:00:06+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `e388ec7c867b6f0b` |  |  |
| 2026-12-25T21:00:07+00:00 | graph-source | 0 | 0.15 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `f20f44eca8b0e192` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-25T21:00:07+00:00 | graph-target | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `fb09f68a7931813f` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=52 |
| 2026-12-25T21:00:18+00:00 | build-0 | 0 | 11.07 | `bash -c 'dotnet build --nologo'` | `933712cb0c505b1a` |  |  |
| 2026-12-25T21:00:30+00:00 | idiom-0 | 0 | 12.23 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-25T21:01:06+00:00 | tests-0 | 0 | 35.3 | `bash -c 'dotnet test --nologo'` | `97cdef2e01a2fb2d` | Passed!  - Failed:     0, Passed:    82, Skipped:     0, Total:    82, Duration: 30 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-25T21:11:41+00:00 | spec-0 | 0 | 635.05 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `a82c778dc758cd1f` | AFS-RESULT gate=spec cases=69 failed=0 pending=0 | gate=spec cases=69 failed=0 pending=0 |
| 2026-12-25T21:11:42+00:00 | crap-0 | 0 | 0.89 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-25T21:17:20+00:00 | mutation_full-0 | 0 | 337.97 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `07dc1ee14ef7ec37` |  | gate=mutation score=0.957 threshold=0.8 killed=45 survived=2 files=7 base=all |
