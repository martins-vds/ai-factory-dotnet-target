## Handoff — afs-program-orchestrator · 2026-12-25
**State:** needs human  ·  **Branch / PR:** afs/bwc-104-created-date-handoff-70  ·  **Last commit:** ed84a2b065c5ead164b671fba15dde99bdefcde6
### Done
- Operator ruling on #139 and #147 assigned validation to the shared use case. BWC-102 continuation #150 and its parents #148 and #140 merged bottom-up; #136 merged to main.
- `check_dispatch_paths.py --tickets BWC-103,BWC-104` passed with two tickets and zero conflicts. Both Migrators were dispatched concurrently: #151 and #152.
- BWC-103's independent Verifier #154 returned pass and merged with `afs-merge verifier`; #152 merged to main. Main was merged into #151's branch.
- The BWC-104 continuation #156 produced #157. Its handoff records six customer-spec failures and the unresolved createdDate representation. The blocker was escalated on #156.
### Remaining
- [ ] Obtain an operator ruling on the POST, PUT and GET createdDate representation and authorize any necessary file scope or role-owned plan/spec changes.
- [ ] Resume BWC-104 from the latest handoff on #157 in a fresh continuation; add the cross-request regression test and complete all gates and ledger evidence.
- [ ] Once complete and green, merge the BWC-104 stack using `afs-merge`, then run slice acceptance and the operator-authorized deferred human check.
### Decisions made
- No new date representation or scope decision.
### Blockers / questions
- POST serializes a local offset; SQL Server reload yields an unspecified DateTime kind, so PUT and GET omit the offset. The edit spec requires the POST and PUT strings to match. See `.migration/handoffs/BWC-104.md` on #157 and issue #156.
- #157's base has advanced since its last head. Refresh the stack only after the active worker has stopped; obtain current green checks before any merge.
### Failing commands
- BWC-104 `afs-gates --ticket BWC-104 --only build,idiom,tests,spec` exited 1: six edit-spec createdDate mismatches. See its journal and handoff on #157; CRAP and mutation were not run.
### Next step for the next session
Read the ruling on #156 and the latest BWC-104 handoff, restart setup, and dispatch a fresh scoped continuation from #157's branch.
