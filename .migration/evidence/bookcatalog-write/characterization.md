# BookCatalog write characterization — Windows recording pending

Source pin: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`

## Prepared Windows requests

- `.migration/characterization/requests/bookcatalog-write-1-seeded.yaml` contains 32 ordered exchanges. It starts with the seeded catalog, records anti-forgery failures, invalid Create/Edit forms, Edit boundaries, and Delete behavior, then deletes seeded IDs 1–7 and requests the resulting catalog.
- `.migration/characterization/requests/bookcatalog-write-2-empty.yaml` contains 4 exchanges. It follows the first file in the same recorder run, starts after the seeded rows have been deleted, submits an encoded Create form with an arbitrary short ISBN and the 1800 year boundary, then requests the catalog again.
- The AFS recorder processes request files in sorted order and keeps one running application and cookie-aware client across exchanges. `form_from` is used for normal form submissions so the recorder fetches the form, hidden anti-forgery inputs, and cookies; its HTTP client records redirects without following them.

These are requests only. No HTTP response in this file is an observation until a new Windows run records it.

## Existing test inventory

The pinned `shared-legacy-app` has no test attributes or test project for its MVC application. The source repository's `tests/BookCatalog.Tests/BehaviorTests.cs` is for the modernized application, not the legacy MVC runtime. It covers:

- invalid Create title/author and years 1799/2101, and a 201-character title (`BehaviorTests.cs:43-68`);
- anti-forgery failure on Create, Edit, and Delete (`BehaviorTests.cs:70-80`);
- Create/Edit/Delete persistence, creation-date preservation, and active/inactive visibility (`BehaviorTests.cs:82-121`);
- missing Details/Edit/Delete GETs (`BehaviorTests.cs:123-132`);
- preservation of identity, nullable fields, and creation time when editing an imported record (`BehaviorTests.cs:134-167`).

Those assertions are useful test-inventory context, not legacy-runtime observations.

## Predicted versus observed

No new Windows recording exists yet, so there are no observed outcomes and no predicted/observed comparisons. Source-based predictions from the pinned controller and model were used only to prepare the requests; they are not recording oracles.

The read workflow's existing AFS recording run is #30, and the repository's Actions history has no newer AFS record run for this write slice. The configured workflow is `.github/workflows/afs-record.yml`, with `workflow_dispatch` on `windows-latest`. This session cannot dispatch it through the available Actions tools. Do not write spec cases, mark ledger entries characterized, or report response statuses/messages until the dispatcher runs the workflow and the recordings PR is merged into this branch.

## Decisions and open questions

- Existing quirk #75 remains open; the short arbitrary ISBN submissions are intended to record behavior, not to settle the decision.
- Existing quirk #20 remains open; the missing-ID Delete POST is included for a recorded oracle.
- Ruling #18 rejects migrating the schema-drop behavior for the read slice. These CRUD exchanges can show state changes across requests but do not change the model or trigger application restart, so they cannot establish what happens after a model change.
- The target write JSON request/response contract and status codes remain for an operator ruling. No write spec was created without recorded outputs or that ruling.
