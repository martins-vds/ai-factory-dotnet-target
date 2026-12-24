# Run journal: acceptance-bookcatalog-33

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-24T01:49:26+00:00 | runtime | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-24T01:49:26+00:00 | harness-integrity | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `54ae2c2f73c2596c` |  |  |
| 2026-12-24T01:49:27+00:00 | services | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-24T01:49:27+00:00 | graph-freshness | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `53a30147c77c7ba4` |  |  |
| 2026-12-24T01:49:27+00:00 | graph-source | 0 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `604625df037e5302` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-24T01:49:27+00:00 | graph-target | 1 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `d6b69f0231fd5bb9` | ::error::graph gate (target): endpoint=GET /books (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: re | gate=graph side=target verdict=fail failures=2 entry_points=4 reaching_data=2 enriched_edges=12 |
