# AI Factory Swarm: .NET stand-in target

The public stand-in for milestone **M7** of the [AI Factory Swarm](https://github.com/martins-vds/ai-factory-swarm)
([#329](https://github.com/martins-vds/ai-factory-swarm/issues/329)): a subset of an ASP.NET MVC 5 application's
endpoints migrated to **Azure Functions** (isolated worker model) on **.NET 11**, with the new stacks onboarded
through bootstrap (ADR-0100 to ADR-0102).

## Source

`shared-legacy-app` (BookCatalog: ASP.NET MVC 5 on .NET Framework 4.8, EF6, SQL Server LocalDB) from
[microsoft/dotnet-modernization-for-beginners](https://github.com/microsoft/dotnet-modernization-for-beginners) at
commit `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`, MIT License, Copyright (c) Microsoft Corporation. It is read in
place at that pinned commit and never copied or changed here.

## Layout

Everything the migration produces lives in this repository: `.migration/` (profile, capability checklist, graphs,
slices, evidence) and the target code, added by pull requests.
