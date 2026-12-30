# Run journal: bookcatalog-data

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-30T17:17:01+00:00 | runtime | 0 | 0.05 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-30T17:17:01+00:00 | harness-integrity | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `b64c87da7263d36a` |  |  |
| 2026-12-30T17:17:01+00:00 | services | 0 | 0.12 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-30T17:17:01+00:00 | graph-freshness | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `f078d10f86e19d81` |  |  |
| 2026-12-30T17:17:01+00:00 | graph-source | 0 | 0.13 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `554af5a4d5a4eddb` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-30T17:17:02+00:00 | graph-target | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `b510c780f91e1bf8` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=73 |
| 2026-12-30T17:17:13+00:00 | build-0 | 0 | 11.41 | `bash -c 'dotnet build --nologo'` | `069bd38477f1604b` |  |  |
| 2026-12-30T17:17:23+00:00 | idiom-0 | 0 | 9.59 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-30T17:18:05+00:00 | tests-0 | 0 | 42.16 | `bash -c 'dotnet test --nologo'` | `2f4031b63d885fc3` | Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 20 s - BookCatalog.DataTransfer.Tests.d |  |
| 2026-12-30T17:29:10+00:00 | spec-0 | 0 | 665.06 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `92209aae0289c719` | AFS-RESULT gate=spec cases=76 failed=0 pending=0 | gate=spec cases=76 failed=0 pending=0 |
| 2026-12-30T17:29:56+00:00 | crap-0 | 0 | 45.36 | `bash -c 'python .migration/harness/tools/afs-crap'` | `f1cc8ee4b831fd6f` | Passed!  - Failed:     0, Passed:    23, Skipped:     0, Total:    23, Duration: 9 s - BookCatalog.DataTransfer.Tests.dl | gate=crap verdict=pass projects=2 files=13 over=0 errors=0 threshold=30 base=all |
| 2026-12-30T17:42:48+00:00 | mutation_full-0 | 0 | 772.08 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `f88158f5022166be` |  | gate=mutation score=0.859 threshold=0.8 killed=201 survived=33 files=11 base=all |
