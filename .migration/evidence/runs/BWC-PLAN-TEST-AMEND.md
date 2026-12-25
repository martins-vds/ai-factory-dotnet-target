# Run journal: BWC-PLAN-TEST-AMEND

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-25T15:48:49+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-25T15:49:42+00:00 | dispatch-paths | 0 | 0.03 | `python .migration/harness/tools/check_dispatch_paths.py --tickets BWC-103,BWC-104` | `45a97f9e5c585f18` |  | gate=dispatch-paths work=2 conflicts=0 |
