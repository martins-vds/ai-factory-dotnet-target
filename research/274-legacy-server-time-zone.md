# Research #274: legacy server time zone for stored `CreatedDate` values

Question: [martins-vds/ai-factory-dotnet-target#274](https://github.com/martins-vds/ai-factory-dotnet-target/issues/274).
Sources pinned at legacy `microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8` (`L@` below)
and target `martins-vds/ai-factory-dotnet-target@afd2629752c272bc01de74f390d8aa71088fd497` (`T@` below).

## Answer

- **The legacy server's time zone cannot be determined from the evidence.** No code, config, schema, snapshot value or doc in either repo names one, and no legacy production server or deployment is described anywhere (the legacy app is documented only as an IIS Express + LocalDB sample).
- **For the data the transfer actually moves, it doesn't matter:** all 7 `CreatedDate` values in the pinned snapshot are the seed's midnight constants (`new DateTime(y, m, d)`), not `DateTime.Now` readings, so no moved value came from a server clock in any zone.
- **Whether the target's local time "matches" is also not determinable:** the target repo declares no Function App OS, plan or `WEBSITE_TIME_ZONE`. Per Microsoft docs, an App Service/Functions app's time zone is UTC unless `WEBSITE_TIME_ZONE` is set, and on Linux Consumption/Flex Consumption that setting isn't supported.
- So rows the target creates will be stamped in whatever zone its host runs (UTC by default on Azure), and the choice of zone for new rows is a decision, not a fact to recover.

## Evidence (facts, each with its source)

### Legacy app (`L@`, folder `shared-legacy-app/`)

| # | Fact | Source |
|---|---|---|
| L1 | `CreatedDate` is a plain `DateTime`; the `Book` constructor sets it to `DateTime.Now`. | `src/BookCatalog.Web/Models/Book.cs:28,30-34` |
| L2 | `Create` (POST) overwrites it with `DateTime.Now` before saving. | `src/BookCatalog.Web/Controllers/BooksController.cs:44` |
| L3 | The seed sets every row's `CreatedDate` to a date-only constant, e.g. `new DateTime(2001, 3, 15)` (7 rows). | `src/BookCatalog.Web/Models/ApplicationDbContext.cs:32-38` |
| L4 | `Web.config` has no `<globalization>` element, no culture/time-zone setting, no app setting about time; the store is `(LocalDB)\MSSQLLocalDB` attaching `|DataDirectory|\BookCatalog.mdf`. | `src/BookCatalog.Web/Web.config:6-19` |
| L5 | `OnModelCreating` configures nothing (no column type, no SQL default such as `GETDATE()`/`SYSDATETIME()`), so the value written is the one .NET supplies. | `src/BookCatalog.Web/Models/ApplicationDbContext.cs:15-18` |
| L6 | The project runs under IIS Express (`UseIISExpress`, `IISUrl http://localhost:52000/`); no other host is configured. | `src/BookCatalog.Web/BookCatalog.Web.csproj:18-23,153-157` |
| L7 | The README describes it as a sample run locally with Visual Studio, IIS Express and LocalDB, "Sample data only"; it describes no production server. | `README.md:8,16-27` |
| L8 | The list page also shows `DateTime.Now` ("Last updated"), likewise unzoned. | `src/BookCatalog.Web/Views/Books/Index.cshtml:57` |
| L9 | The repo's data-transfer reference says exported timestamps have "no time-zone suffix. Don't convert them to UTC". | `docs/data-transfer.md:120` |
| L10 | The repo's only Azure template (`examples/azure/main.bicep`) is for the *upgraded* ASP.NET Core app on Linux App Service (`linuxFxVersion: 'DOTNETCORE\|10.0'`); it sets no `WEBSITE_TIME_ZONE`, and the lab says it "has not had a live Azure walkthrough". It is not a record of the legacy server. | `examples/azure/main.bicep:96-113`; `07-cloud/deployment.md:5,15` |

Searched across all 24 files under `shared-legacy-app/` plus `docs/data-transfer.md`, `07-cloud/deployment.md` and `examples/azure/main.bicep` for `time zone|timezone|utc|culture|globalization|GETDATE|SYSDATETIME|WEBSITE_TIME_ZONE|TZ`: no time-zone setting exists.

### Pinned snapshot (#245)

| # | Fact | Source |
|---|---|---|
| S1 | The snapshot source is the **seeded** legacy LocalDB, created by one run of the legacy app's `Application_Start` on a `windows-latest` runner; not a production database. | [#245 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/245#issuecomment-8203500175); `T@.migration/profile.yaml` (`data.snapshot*` comments) |
| S2 | Artifact `afs-snapshot` of run [52466244577](https://github.com/martins-vds/ai-factory-dotnet-target/actions/runs/52466244577): `Books.csv` has 7 rows; manifest `rows: 7`, `sha256: 320994c3…54d208`, no zone field. | downloaded artifact (inspected locally, not committed) |
| S3 | All 7 `CreatedDate` values are `YYYY-MM-DD 00:00:00`, naive, and equal L3's constants row for row (2001-03-15, 2000-06-01, 2001-01-10, 2008-08-11, 1999-12-01, 2001-07-22, 2001-11-06). None is a `DateTime.Now` reading. | S2 vs L3 |
| S4 | There is no later production cutover or final snapshot. | [#247 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/247#issuecomment-8172786948); [#245 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/245#issuecomment-8203500175) ("Refresh and cutover state") |

### Target repo (`T@`)

| # | Fact | Source |
|---|---|---|
| T1 | Create stamps `DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified)`: the host's local wall-clock time, kind dropped. | `src/BookCatalog.Functions/BookMutations.cs:18` |
| T2 | The column is `datetime2 NOT NULL`, no default, no zone/offset. | `database/migrations/0001-books.up.sql:4` |
| T3 | The transfer copies `CreatedDate` unchanged, no zone conversion. | [#246 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/246#issuecomment-8203525745) §1; `.migration/spec/bookcatalog-data/books-transfer.yaml` (rule `created-date-unchanged`); `.migration/evidence/data/BCD-102.md:37` |
| T4 | **No hosting definition exists**: no Bicep/Terraform/azd/infra files; `host.json` is `{"version": "2.0"}`; `local.settings.json` sets only `FUNCTIONS_WORKER_RUNTIME`. Nothing records the Function App's OS, plan, region or `WEBSITE_TIME_ZONE`. | `git ls-tree` of `T@`; `src/BookCatalog.Functions/host.json`; `src/BookCatalog.Functions/local.settings.json` |
| T5 | The profile names target stacks (`dotnet-11`, `azure-functions-4`, `sql-server-2022`) but no OS or plan. | `.migration/profile.yaml` (`target.stacks`) |
| T6 | Harness skill guidance (not a deployment record) assumes Linux: "the function app runs on Linux, so `DateTime.Now` is UTC unless a time zone is set". No repo file or ruling confirms the target OS. | `.github/skills/afs-mvc5-to-functions/SKILL.md:90-91`; `.github/skills/afs-dotnet-modernization/SKILL.md:83-84` |
| T7 | The ledger still lists the production data store's fate as unresolved under quirk #18; #18's ruling covers schema at startup, not zones. | `.migration/ledger/catalog.localdb.yaml:23-24`; [#18 ruling](https://github.com/martins-vds/ai-factory-dotnet-target/issues/18#issuecomment-8013326599) |
| T8 | Decision map #211 and issue search (`time zone`, `Linux`, `hosting plan`, `deploy`) contain no ruling on the target's OS, plan or time zone. | [#211](https://github.com/martins-vds/ai-factory-dotnet-target/issues/211); `gh search issues` |

## Unknowable from the available evidence

1. **The legacy production server's time zone.** No legacy source names one (L4–L7, L10), and every snapshot value is a seed constant (S3), so the data can't reveal one either. Nothing in the evidence shows a legacy production server existed at all (L7, S1, S4).
2. **The time zone of the snapshot runner** (`windows-latest`) is not recorded, but it is irrelevant: no snapshot value was produced by its clock (S3).
3. **The target Function App's OS and hosting plan**, and so whether `WEBSITE_TIME_ZONE` is even available to it (T4, T5, T8). The Linux assumption in T6 is guidance, not a recorded fact.
4. **What zone users meant `CreatedDate` to be in.** The UI only shows its date part (`Views/Books/Details.cshtml:41`, `MMMM dd, yyyy`); no requirement states a zone.

## Target platform facts (Microsoft docs, fetched 2026-12-30)

- **`DateTime.Now`** returns "the current date and time on this computer, expressed as the local time", with `Kind` = `Local`. — <https://learn.microsoft.com/dotnet/api/system.datetime.now>
- **`DateTime.SpecifyKind`** "is not a time zone conversion method… it leaves the time… unchanged, and sets the Kind property". So T1 stores the host's local wall-clock time unchanged. — <https://learn.microsoft.com/dotnet/api/system.datetime.specifykind>
- **App Service default:** "`WEBSITE_TIME_ZONE`: By default, the time zone for the app is always UTC… If the specified value isn't recognized, the app uses UTC." — <https://learn.microsoft.com/azure/app-service/reference-app-settings> (App environment). Azure Functions is hosted on App Service, and the Functions settings page points there. — <https://learn.microsoft.com/azure/azure-functions/functions-app-settings>
- **Functions `WEBSITE_TIME_ZONE`:** "Allows you to set the timezone for your function app." Values: Windows, all plans, a Windows zone name (`tzutil.exe /L`, e.g. `Eastern Standard Time`); Linux, Premium and Dedicated, a tz database name (e.g. `America/New_York`). It adjusts for daylight saving time. — <https://learn.microsoft.com/azure/azure-functions/functions-app-settings#website_time_zone>
- **Limitation:** "`WEBSITE_TIME_ZONE` and `TZ` aren't currently supported when running on Linux in a Flex Consumption or Consumption plan… [they] can create SSL-related issues and cause metrics to stop working." — same page.
- Not verified here: the local zone of `func start` on a developer machine or CI runner (that machine's own setting; T1 would use it during local runs and spec gates).

## Options for the decision (none chosen)

1. **Leave the host at its default zone** (UTC on Azure unless set). Moved rows stay as they are (seed midnights, S3); new rows are UTC wall-clock. Record in the ledger (`catalog.book-mutations` / `books.create`) that new `CreatedDate` values are UTC.
2. **Set `WEBSITE_TIME_ZONE` to a named zone** chosen by the operator as a ruling, not inferred from the legacy app. Only possible on Windows (any plan) or Linux Premium/Dedicated; this also constrains the plan choice (T4).
3. **Change the target to write an explicit zone** (e.g. `DateTime.UtcNow`, or `DateTimeOffset`/`datetimeoffset`). An approved divergence from L1/L2 and the `books.create` ledger rule; needs a ruling and spec/test updates.
4. **One-time conversion of moved rows.** Not supported by the evidence: the source zone is unknown and #246 rules values unchanged (T3). The moved values are date-only seed constants (S3), so nothing would be recovered by converting them.
5. **Defer**: record the zone of new rows as an open production-readiness item until the hosting plan/OS is decided (T4, T8), then pick 1, 2 or 3.
