# Run journal: publish-bookcatalog-15

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-23T17:43:19+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-23T17:44:06+00:00 | state-validation | 0 | 0.68 | `python .migration/harness/tools/validate.py .migration` | `e422044d94e80af1` |  |  |
| 2026-12-23T17:44:06+00:00 | plan-validation | 0 | 0.1 | `python .migration/harness/tools/check_plan.py .migration` | `306a3d46818a12b5` |  |  |
| 2026-12-23T17:44:16+00:00 | preflight | 0 | 3.86 | `python .migration/harness/tools/afs-preflight --base origin/main` | `ce9e8e1505fd691c` | AFS-RESULT check=preflight base=origin/main failed=0 | check=preflight base=origin/main failed=0 |
| 2026-12-23T17:44:31+00:00 | final-validation | 0 | 0.58 | `python .migration/harness/tools/validate.py .migration` | `e422044d94e80af1` |  |  |
