> source: microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8 source_sha: b5a660551c75405a0a1e5ac7e7cdc06379b429c8

# Graph gate: source

- 75 nodes, 87 edges
- Edges added by harness enrichers: 20

## Required types (profile graph.require)


## Data paths (slice specs data_paths)

- none declared

## Entry points reaching data (for review)

- 0 of 0 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=source verdict=pass failures=0 entry_points=0 reaching_data=0 enriched_edges=20

# Graph check: BookCatalog

- Commit: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` · analyzed 2026-12-23T00:33:35Z
- Languages: csharp, css, razor, markdown · frameworks: ASP.NET MVC 5, Entity Framework 6
- 75 nodes, 87 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | **0** | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | **0** | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 5 | business flows → slice anchors |
| `step` | 15 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 10 | dependency resolution |
| `reads_from` | 1 | data access (read) |
| `writes_to` | 1 | data access (write) |
| `routes` | 1 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 15 | flow → step |

## All node types

`file` 16, `step` 15, `method` 13, `function` 9, `config` 7, `class` 7, `flow` 5, `domain` 2, `document` 1

## All edge types

`contains` 29, `flow_step` 15, `depends_on` 11, `calls` 10, `configures` 7, `contains_flow` 5, `imports` 3, `documents` 2, `reads_from` 1, `writes_to` 1, `routes` 1, `serves` 1, `cross_domain` 1
