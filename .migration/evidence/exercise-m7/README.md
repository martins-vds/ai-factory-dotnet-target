# M7 path exercises (martins-vds/ai-factory-swarm#329)

The seeded inputs behind `.migration/evidence/runs/EXERCISE-M7.md`. Each harness tool there was run through `afs-run`
once on a passing input and once on a failing one, so `harness_coverage.py` sees both sides of the gate.

- **Graphs:** the committed source graph, plus two domain-graph copies. `domain-mislabelled.json` has one flow
  entry point mislabelled (`align_domain` fixes it). `domain-file-entry.json` has a flow entry point given as a file
  path (`check_domain_coverage` passes on it).
- **Layering:** the stand-in profile, plus a `layering:` contract that the Functions code meets (`-ok`) and one it
  breaks, by forbidding EF Core in `BookQueries.cs` (`-violation`).
- **Stacks:** the profile, plus an unmatched `wcf-4` source stack. **Rule packs:** a pack without `enricher`.
- **UI:** a two-file htmx app. `ui/` has an `hx-post` that nothing handles errors for; `ui-ok/` sets
  `htmx.config.responseHandling`. The M7 targets are API-only.
- **Data:** a Books snapshot of the legacy seed rows (`ApplicationDbContext.cs`, at the pinned source) and its
  target export. `target-changed/` has one changed title. `empty/` has no CSV.

Some commands name paths outside the repo: the pinned legacy checkout in `/tmp/ex/legacy`, and scratch copies.
The CRAP rows use synthetic LCOV, all lines uncovered or all covered, to drive the gate's verdict. Two rows were left
out because those runs crashed: `stack_packs` and `afs-record` on a missing input. The harness fixes are #458 and the
stack_packs follow-up.
