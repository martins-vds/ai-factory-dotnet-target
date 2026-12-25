> target_commit: 051416a2b1668f51cdb37d2ca093ca38d0cb8852 tree.src: 75554947da430947f0ea76f7213379876a03d80f

# Graph gate: target

- 36 nodes, 39 edges
- Edges added by harness enrichers: 12

## Required types (profile graph.require)

- node `endpoint`: 2
- node `table`: 1
- edge `routes`: 2
- edge `reads_from`: 3

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`
- `bookcatalog-write` **endpoint=POST /api/books**: no matching node (match a node's name, or the end of its file path or id) _(not built yet: BWC-102, BWC-103, BWC-104 open)_
- `bookcatalog-write` **endpoint=PUT /api/books/{id}**: no matching node (match a node's name, or the end of its file path or id) _(not built yet: BWC-102, BWC-103, BWC-104 open)_
- `bookcatalog-write` **endpoint=DELETE /api/books/{id}**: no matching node (match a node's name, or the end of its file path or id) _(not built yet: BWC-102, BWC-103, BWC-104 open)_

## Entry points owned by a slice (ADR-0026)

- 2 owned, 0 not owned

## Entry points reaching data (for review)

- 2 of 2 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=2 reaching_data=2 enriched_edges=12

# Graph check: BookCatalog.Functions

- Commit: `051416a2b1668f51cdb37d2ca093ca38d0cb8852` · analyzed 2026-12-25T06:11:53.323Z
- Languages: csharp, json · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 36 nodes, 39 edges, 3 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 2 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 1 | bounded contexts |
| `flow` | 2 | business flows → slice anchors |
| `step` | 6 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 6 | dependency resolution |
| `reads_from` | 3 | data access (read) |
| `writes_to` | **0** | data access (write) |
| `routes` | 2 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 2 | domain → flow |
| `flow_step` | 6 | flow → step |

## All node types

`method` 8, `step` 6, `file` 5, `class` 4, `function` 4, `config` 3, `endpoint` 2, `flow` 2, `table` 1, `domain` 1

## All edge types

`contains` 12, `calls` 6, `flow_step` 6, `depends_on` 5, `configures` 3, `reads_from` 3, `routes` 2, `contains_flow` 2
