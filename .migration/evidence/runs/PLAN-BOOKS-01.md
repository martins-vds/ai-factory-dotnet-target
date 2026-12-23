# Run journal: PLAN-BOOKS-01

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-23T15:27:10+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-23T15:28:49+00:00 | target-working-graph | 1 | 0.04 | `python .migration/harness/tools/afs-understand --side target --deterministic --working-tree --gate` | `5a9fa84cb7bc6378` |  |  |
| 2026-12-23T15:28:49+00:00 | source-graph | 0 | 0.09 | `python .migration/harness/tools/graph_gate.py --side source --require-graph` | `604625df037e5302` |  | gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61 |
