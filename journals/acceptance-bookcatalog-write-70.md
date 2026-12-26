# Run journal: acceptance-bookcatalog-write-70

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-26T10:27:25+00:00 | runtime | 0 | 0.06 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_runtime.py` | `9e45ca0e75a45eb8` |  |  |
| 2026-12-26T10:27:25+00:00 | harness-integrity | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_installed.py` | `a3735cc169cbc117` |  |  |
| 2026-12-26T10:27:26+00:00 | services | 0 | 0.14 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-services check` | `274667623a156426` |  |  |
| 2026-12-26T10:27:26+00:00 | graph-freshness | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/check_graph_fresh.py --require source,target` | `b7820ee0aeb56c38` |  |  |
| 2026-12-26T10:27:26+00:00 | graph-source | 0 | 0.16 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side source --require-graph` | `f20f44eca8b0e192` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
| 2026-12-26T10:27:26+00:00 | graph-target | 1 | 0.17 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/graph_gate.py --side target --require-graph --enforce-ownership` | `1768f1bece273e40` | ::error::graph gate (target): endpoint=DELETE /books/{id} (src/BookCatalog.Functions/BooksEditDeleteFunctions.cs) is own | gate=graph side=target verdict=fail failures=5 entry_points=10 reaching_data=5 enriched_edges=48 |
