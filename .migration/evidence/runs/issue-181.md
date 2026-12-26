# Run journal: issue-181

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-26T05:38:28+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-26T05:39:01+00:00 | spec-check-before | 1 | 0.49 | `python .migration/harness/tools/afs-spec check --require` | `7fc7ade5734858a2` |  | gate=spec-check files=5 problems=3 |
| 2026-12-26T05:39:11+00:00 | spec-check | 1 | 0.5 | `python .migration/harness/tools/afs-spec check --require` | `7fc7ade5734858a2` |  | gate=spec-check files=5 problems=3 |
