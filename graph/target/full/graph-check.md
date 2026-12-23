> target_commit: ad9fed6da4c4d5d89ce48d1771d90014abf26f6b tree.src: 75554947da430947f0ea76f7213379876a03d80f

# Graph gate: target

- 42 nodes, 45 edges
- Edges added by harness enrichers: 12

## Required types (profile graph.require)

- node `endpoint`: 2
- node `table`: 1
- edge `routes`: 2
- edge `reads_from`: 2

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`

## Entry points owned by a slice (ADR-0026)

- 2 owned, 0 not owned

## Entry points reaching data (for review)

- 2 of 2 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=2 reaching_data=2 enriched_edges=12

# Graph check: BookCatalog.Functions

- Commit: `ad9fed6da4c4d5d89ce48d1771d90014abf26f6b` · analyzed 2026-12-23T22:55:00.000Z
- Languages: csharp, json · frameworks: Azure Functions, Entity Framework Core
- 42 nodes, 45 edges, 3 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 2 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 3 | business flows → slice anchors |
| `step` | 10 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 6 | dependency resolution |
| `reads_from` | 2 | data access (read) |
| `writes_to` | **0** | data access (write) |
| `routes` | 2 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 3 | domain → flow |
| `flow_step` | 10 | flow → step |

## All node types

`step` 10, `method` 8, `file` 5, `class` 4, `function` 4, `config` 3, `flow` 3, `endpoint` 2, `domain` 2, `table` 1

## All edge types

`contains` 12, `flow_step` 10, `depends_on` 6, `calls` 6, `configures` 3, `contains_flow` 3, `routes` 2, `reads_from` 2, `cross_domain` 1
