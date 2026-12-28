# Run journal: AFS-DRILL

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-28T20:30:43+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-28T20:30:44+00:00 | harness-integrity | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `a2c03cc24a30d9c3` |  |  |
| 2026-12-28T20:30:44+00:00 | services | 0 | 0.11 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-28T20:30:44+00:00 | graph-freshness | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `90988d5b4a18cc8a` |  |  |
| 2026-12-28T20:30:44+00:00 | graph-source | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `2023bdd7283293f6` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-28T20:30:44+00:00 | graph-target | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `7d1fc0fd0136203b` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=55 |
| 2026-12-28T20:30:55+00:00 | build-0 | 0 | 10.09 | `bash -c 'dotnet build --nologo'` | `7091111adbe4ea84` |  |  |
| 2026-12-28T20:31:05+00:00 | idiom-0 | 0 | 9.94 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-28T20:31:40+00:00 | tests-0 | 0 | 35.66 | `bash -c 'dotnet test --nologo'` | `9ce867b780b75294` | Passed!  - Failed:     0, Passed:    88, Skipped:     0, Total:    88, Duration: 30 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-28T20:41:31+00:00 | spec-0 | 0 | 590.87 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `a6bb23791377fd14` | AFS-RESULT gate=spec cases=71 failed=0 pending=0 | gate=spec cases=71 failed=0 pending=0 |
| 2026-12-28T20:41:31+00:00 | crap-0 | 0 | 0.06 | `bash -c 'python .migration/harness/tools/afs-crap'` | `a9bce91c15560e9a` |  | gate=crap verdict=pass reason=no-csharp-changed base=origin/main |
| 2026-12-28T20:47:35+00:00 | mutation_full-0 | 0 | 363.53 | `bash -c 'python .migration/harness/tools/afs-mutation --all'` | `07dc1ee14ef7ec37` |  | gate=mutation score=0.957 threshold=0.8 killed=45 survived=2 files=7 base=all |
