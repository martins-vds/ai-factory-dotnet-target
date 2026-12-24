> target_commit: 33154412fdea495f0d48c8ad5a334eca421f011c tree.src: 75554947da430947f0ea76f7213379876a03d80f

# Graph gate: target

- 40 nodes, 45 edges
- Edges added by harness enrichers: 12

## Required types (profile graph.require)

- node `endpoint`: 4
- node `table`: 1
- edge `routes`: 4
- edge `reads_from`: 2

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`

## Entry points owned by a slice (ADR-0026)

- 2 owned, 2 not owned
  - endpoint=GET /books (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=GET /books/{id} (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it

## Entry points reaching data (for review)

- 2 of 4 pages/endpoints
  - no path: endpoint `GET /books`
  - no path: endpoint `GET /books/{id}`

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=4 reaching_data=2 enriched_edges=12

# Graph check: BookCatalog.Functions

- Commit: `33154412fdea495f0d48c8ad5a334eca421f011c` · analyzed 2026-12-24T01:46:52.673Z
- Languages: csharp, csproj, json · frameworks: Azure Functions, Entity Framework Core
- 40 nodes, 45 edges, 3 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 4 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 1 | bounded contexts |
| `flow` | 2 | business flows → slice anchors |
| `step` | 7 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 6 | dependency resolution |
| `reads_from` | 2 | data access (read) |
| `writes_to` | **0** | data access (write) |
| `routes` | 4 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 2 | domain → flow |
| `flow_step` | 7 | flow → step |

## All node types

`method` 8, `step` 7, `file` 5, `config` 4, `class` 4, `function` 4, `endpoint` 4, `flow` 2, `table` 1, `domain` 1

## All edge types

`contains` 14, `depends_on` 7, `flow_step` 7, `calls` 6, `routes` 4, `configures` 3, `reads_from` 2, `contains_flow` 2
