> target_commit: 2b175dd8ba4e654577a7611183a50982ee4434e3 tree.src: ea1087c52f7535768bf1995bc1dca4210497b641

# Graph gate: target

- 92 nodes, 122 edges
- Edges added by harness enrichers: 54

## Required types (profile graph.require)

- node `endpoint`: 5
- node `table`: 1
- edge `routes`: 5
- edge `reads_from`: 4

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`
- `bookcatalog-write` **endpoint=POST /api/books**: `POST /api/books` →routes `BooksCreateFunctions.CreateBook` →calls `BookMutations.CreateAsync` →writes_to `Book`
- `bookcatalog-write` **endpoint=PUT /api/books/{id}**: `PUT /api/books/{id}` →routes `BooksEditDeleteFunctions.EditBook` →calls `BookMutations.UpdateAsync` →reads_from `Book`
- `bookcatalog-write` **endpoint=DELETE /api/books/{id}**: `DELETE /api/books/{id}` →routes `BooksEditDeleteFunctions.DeleteBook` →calls `BookMutations.DeleteAsync` →reads_from `Book`

## Entry points owned by a slice (ADR-0026)

- 5 owned, 0 not owned

## Entry points reaching data (for review)

- 5 of 5 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=54

# Graph check: BookCatalog.Functions

- Commit: `2b175dd8ba4e654577a7611183a50982ee4434e3` · analyzed 2026-12-26T11:41:32.862Z
- Languages: csharp, json · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 92 nodes, 122 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 5 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 5 | business flows → slice anchors |
| `step` | 15 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 38 | dependency resolution |
| `reads_from` | 4 | data access (read) |
| `writes_to` | 3 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 15 | flow → step |

## All node types

`method` 26, `function` 17, `step` 15, `class` 10, `file` 8, `endpoint` 5, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`calls` 38, `contains` 34, `flow_step` 15, `depends_on` 13, `routes` 5, `contains_flow` 5, `reads_from` 4, `configures` 3, `writes_to` 3, `related` 1, `cross_domain` 1
