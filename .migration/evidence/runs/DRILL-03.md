# Run journal: DRILL-03

Written by `afs-run`, one row per gate run. Raw logs are not committed; the SHA-256 identifies the exact log. Result is the gate tool's own `AFS-RESULT` line.

| UTC | Gate | Exit | Seconds | Command | Log SHA-256 | First highlight | Result |
|---|---|---|---|---|---|---|---|
| 2026-12-29T01:27:32+00:00 | setup-probe | 0 | 0.0 | `true` | `e3b0c44298fc1c14` |  |  |
| 2026-12-29T01:28:18+00:00 | build-0 | 0 | 11.7 | `bash -c 'dotnet build --nologo'` | `0a8ff1b52ada7893` |  |  |
| 2026-12-29T01:28:36+00:00 | idiom-0 | 0 | 18.07 | `bash -c 'dotnet format --verify-no-changes'` | `e3b0c44298fc1c14` |  |  |
| 2026-12-29T01:28:37+00:00 | tests-0 | 1 | 0.0 | `bash -c 'sh -c '"'"'echo "FAILED drill/test_total.py::test_total_is_never_negative"; exit 1'"'"''` | `4e1084627cea1fc6` | FAILED drill/test_total.py::test_total_is_never_negative |  |
| 2026-12-29T01:46:39+00:00 | spec-0 | 0 | 1082.83 | `bash -c 'python .migration/harness/tools/afs-spec run'` | `d1a770dbf8908a85` | AFS-RESULT gate=spec cases=71 failed=0 pending=0 | gate=spec cases=71 failed=0 pending=0 |
| 2026-12-29T01:46:40+00:00 | crap-0 | 0 | 0.07 | `bash -c 'python .migration/harness/tools/afs-crap'` | `a9bce91c15560e9a` |  | gate=crap verdict=pass reason=no-csharp-changed base=origin/main |
| 2026-12-29T01:46:40+00:00 | mutation_changed-0 | 0 | 0.12 | `bash -c 'python .migration/harness/tools/afs-mutation'` | `36603172da4a0d74` |  | gate=mutation score=n/a reason=no-mutable-code-changed base=origin/main |
| 2026-12-29T01:46:40+00:00 | test-health | 0 | 0.08 | `/opt/hostedtoolcache/Python/3.12.16/x64/bin/python /home/runner/work/ai-factory-dotnet-target/ai-factory-dotnet-target/.migration/harness/tools/afs-test-health --check` | `543b2c63f96c29ad` |  | gate=test-health-check files=0 findings=0 mode=report base=origin/main |
| 2026-12-29T01:47:20+00:00 | migrator-return-validation | 1 | 6.2 | `python .migration/harness/tools/validate.py .migration` | `9e4a8cebc838d23c` | 98 file(s) checked, 4 error(s) |  |
| 2026-12-29T01:47:38+00:00 | migrator-return-validation-2 | 1 | 6.26 | `python .migration/harness/tools/validate.py .migration` | `5657cac0670d5d9b` | 98 file(s) checked, 3 error(s) |  |
| 2026-12-29T01:49:18+00:00 | final-return-validation | 1 | 6.21 | `python .migration/harness/tools/validate.py .migration` | `c7193eb20c5ce061` | 99 file(s) checked, 3 error(s) |  |
