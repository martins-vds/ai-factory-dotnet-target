> target_commit: 9b84cfb75d40553030fa74d2706f467da16d7afa tree.src: ea1087c52f7535768bf1995bc1dca4210497b641

# Graph gate: target

- 90 nodes, 116 edges
- Edges added by harness enrichers: 50

## Required types (profile graph.require)

- node `endpoint`: 10
- node `table`: 1
- edge `routes`: 5
- edge `reads_from`: 5

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book`
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book`
- `bookcatalog-write` **endpoint=POST /api/books**: `POST /api/books` →routes `BooksCreateFunctions.CreateBook` →calls `BookMutations.CreateAsync` →writes_to `Book`
- `bookcatalog-write` **endpoint=PUT /api/books/{id}**: `PUT /api/books/{id}` →routes `BooksEditDeleteFunctions.EditBook` →calls `BookMutations.UpdateAsync` →reads_from `Book`
- `bookcatalog-write` **endpoint=DELETE /api/books/{id}**: `DELETE /api/books/{id}` →routes `BooksEditDeleteFunctions.DeleteBook` →calls `BookMutations.DeleteAsync` →reads_from `Book`

## Entry points owned by a slice (ADR-0026)

- 10 owned, 0 not owned

## Entry points reaching data (for review)

- 10 of 10 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=10 reaching_data=10 enriched_edges=50

# Graph check: BookCatalog.Functions

- Commit: `9b84cfb75d40553030fa74d2706f467da16d7afa` · analyzed 2026-12-26T21:41:06.912Z
- Languages: csharp, json · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 90 nodes, 116 edges, 4 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 10 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 5 | business flows → slice anchors |
| `step` | 16 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 33 | dependency resolution |
| `reads_from` | 5 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 16 | flow → step |

## All node types

`method` 26, `step` 16, `class` 10, `endpoint` 10, `function` 9, `file` 8, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`contains` 34, `calls` 33, `flow_step` 16, `depends_on` 8, `reads_from` 5, `routes` 5, `contains_flow` 5, `writes_to` 4, `configures` 3, `validates` 1, `related` 1, `cross_domain` 1
