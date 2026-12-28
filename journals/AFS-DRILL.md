# Run journal: AFS-DRILL

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-28T22:29:44+00:00 | runtime | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-28T22:29:44+00:00 | harness-integrity | 0 | 0.09 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `8a4d1eb64cd7a898` |  |  |
| 2026-12-28T22:29:44+00:00 | services | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-28T22:29:44+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `78882ebb33ea866f` |  |  |
| 2026-12-28T22:29:44+00:00 | graph-source | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `2023bdd7283293f6` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58 |
| 2026-12-28T22:29:45+00:00 | graph-target | 0 | 0.21 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `b402a449b7376beb` |  | gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=48 |
| 2026-12-28T22:29:56+00:00 | build-0 | 0 | 11.4 | `bash -c 'dotnet build --nologo'` | `281087869910fc6e` |  |  |
| 2026-12-28T22:30:10+00:00 | idiom-0 | 0 | 13.61 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-28T22:30:52+00:00 | tests-0 | 0 | 41.78 | `bash -c 'dotnet test --nologo'` | `fafd8b0d3f3739ad` | Passed!  - Failed:     0, Passed:    88, Skipped:     0, Total:    88, Duration: 36 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-28T22:41:52+00:00 | spec-0 | 0 | 659.89 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `d316e0944661212d` | AFS-RESULT gate=spec cases=71 failed=0 pending=0 | gate=spec cases=71 failed=0 pending=0 |
| 2026-12-28T22:42:39+00:00 | crap-0 | 1 | 46.64 | `bash -c 'python .migration/harness/tools/afs-crap'` | `282f905ea86713ed` | Passed!  - Failed:     0, Passed:    88, Skipped:     0, Total:    88, Duration: 39 s - BookCatalog.Functions.Tests.dll  | gate=crap verdict=fail projects=1 files=8 over=1 errors=0 threshold=0 base=all |
