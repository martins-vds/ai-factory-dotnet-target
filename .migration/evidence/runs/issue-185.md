# Run journal: issue-185

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-26T06:13:55+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-26T06:14:54+00:00 | spec-check | 0 | 0.51 | `python .migration/harness/tools/afs-spec check --require` | `991b5a6994ca1c8c` |  | gate=spec-check files=5 problems=0 |
| 2026-12-26T06:14:56+00:00 | spec-rulings | 1 | 0.52 | `python .migration/harness/tools/afs-spec rulings --required` | `18577214e0dc1be4` |  | gate=spec-rulings rulings=6 problems=6 unchecked=0 |
| 2026-12-26T06:15:24+00:00 | build-0 | 0 | 12.26 | `bash -c 'dotnet build --nologo'` | `df40553fdd39694a` |  |  |
| 2026-12-26T06:15:41+00:00 | idiom-0 | 0 | 16.54 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-26T06:16:20+00:00 | tests-0 | 0 | 39.11 | `bash -c 'dotnet test --nologo'` | `c9c6a2715997f38e` | Passed!  - Failed:     0, Passed:    85, Skipped:     0, Total:    85, Duration: 31 s - BookCatalog.Functions.Tests.dll  |  |
| 2026-12-26T06:34:14+00:00 | spec-0 | 0 | 1073.85 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `d1a770dbf8908a85` | AFS-RESULT gate=spec cases=71 failed=0 pending=0 | gate=spec cases=71 failed=0 pending=0 |
| 2026-12-26T06:34:16+00:00 | crap-0 | 0 | 1.58 | `bash -c 'crap4csharp --changed --crap-threshold 30'` | `1b7260a076008322` |  |  |
| 2026-12-26T06:34:16+00:00 | mutation_changed-0 | 0 | 0.1 | `bash -c 'python .migration/harness/tools/afs-mutation'` | `36603172da4a0d74` |  | gate=mutation score=n/a reason=no-mutable-code-changed base=origin/main |
| 2026-12-26T06:34:16+00:00 | test-health | 0 | 0.07 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-test-health --check` | `543b2c63f96c29ad` |  | gate=test-health-check files=0 findings=0 mode=report base=origin/main |
