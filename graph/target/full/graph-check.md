> target_commit: 5d973fdd5e2cefbd96e25684ec27530f60a9ce2e tree.src: ea1087c52f7535768bf1995bc1dca4210497b641

# Graph gate: target

- 88 nodes, 106 edges
- Edges added by harness enrichers: 48

## Required types (profile graph.require)

- node `endpoint`: 10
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

- 5 owned, 5 not owned
  - endpoint=DELETE /books/{id} (src/BookCatalog.Functions/BooksEditDeleteFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=GET /books (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=GET /books/{id} (src/BookCatalog.Functions/BooksFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=POST /books (src/BookCatalog.Functions/BooksCreateFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it
  - endpoint=PUT /books/{id} (src/BookCatalog.Functions/BooksEditDeleteFunctions.cs) is owned by no slice: reach it from a slice's data_paths.target or list it in its entry_points.target, or remove it

## Entry points reaching data (for review)

- 5 of 10 pages/endpoints
  - no path: endpoint `GET /books`
  - no path: endpoint `GET /books/{id}`
  - no path: endpoint `POST /books`
  - no path: endpoint `PUT /books/{id}`
  - no path: endpoint `DELETE /books/{id}`

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=10 reaching_data=5 enriched_edges=48

# Graph check: BookCatalog.Functions

- Commit: `5d973fdd5e2cefbd96e25684ec27530f60a9ce2e` · analyzed 2026-12-26T10:25:25.239745Z
- Languages: csharp, json, xml · frameworks: Azure Functions, Entity Framework Core, HotChocolate GraphQL
- 88 nodes, 106 edges, 4 layers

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
| `step` | 17 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 23 | dependency resolution |
| `reads_from` | 4 | data access (read) |
| `writes_to` | 3 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 5 | domain → flow |
| `flow_step` | 17 | flow → step |

## All node types

`method` 26, `step` 17, `class` 10, `endpoint` 10, `file` 8, `function` 6, `flow` 5, `config` 3, `domain` 2, `table` 1

## All edge types

`contains` 34, `calls` 23, `flow_step` 17, `depends_on` 11, `routes` 5, `contains_flow` 5, `reads_from` 4, `configures` 3, `writes_to` 3, `cross_domain` 1
