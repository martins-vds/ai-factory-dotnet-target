> source: microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8 source_sha: b5a660551c75405a0a1e5ac7e7cdc06379b429c8

# Graph gate: source

- 131 nodes, 157 edges
- Edges added by harness enrichers: 61

## Required types (profile graph.require)

- node `table`: 1
- node `endpoint`: 10
- node `page`: 5
- edge `reads_from`: 7
- edge `writes_to`: 4
- edge `routes`: 34

## Data paths (slice specs data_paths)

- none declared

## Entry points reaching data (for review)

- 15 of 15 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=61

# Graph check: BookCatalog

- Commit: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` · analyzed 2026-12-23T03:58:45.686Z
- Languages: csharp, css, markdown, xml · frameworks: ASP.NET MVC, Entity Framework 6
- 131 nodes, 157 edges, 6 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 10 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | 5 | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 4 | bounded contexts |
| `flow` | 10 | business flows → slice anchors |
| `step` | 37 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 12 | dependency resolution |
| `reads_from` | 7 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 34 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 11 | domain → flow |
| `flow_step` | 37 | flow → step |

## All node types

`step` 37, `method` 21, `file` 16, `function` 12, `endpoint` 10, `flow` 10, `config` 7, `class` 7, `page` 5, `domain` 4, `document` 1, `table` 1

## All edge types

`flow_step` 37, `routes` 34, `contains` 28, `depends_on` 13, `calls` 12, `contains_flow` 11, `reads_from` 7, `configures` 7, `writes_to` 4, `documents` 2, `cross_domain` 2
