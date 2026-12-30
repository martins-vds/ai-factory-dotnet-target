> target_commit: f35705ebc7fe59f423a3667081564c4fb0ae0556 tree.src: 30a1903f752e4fb37d077875df768b94e69dba01

# Graph gate: target

- 118 nodes, 142 edges
- Edges added by harness enrichers: 72

## Required types (profile graph.require)

- node `endpoint`: 5
- node `table`: 1
- edge `routes`: 5
- edge `reads_from`: 7

## Data paths (slice specs data_paths)

- `bookcatalog-data` **command=bookcatalog-data-load**: `bookcatalog-data-load` →writes_to `Book` — reaches 1 data node(s): Book
- `bookcatalog-data` **command=bookcatalog-data-export**: `bookcatalog-data-export` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-read` **endpoint=GET /api/books**: `GET /api/books` →routes `BooksFunctions.ListBooks` →calls `BookQueries.ListAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-read` **endpoint=GET /api/books/{id}**: `GET /api/books/{id}` →routes `BooksFunctions.GetBook` →calls `BookQueries.FindAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=POST /api/books**: `POST /api/books` →routes `BooksCreateFunctions.CreateBook` →calls `BookMutations.CreateAsync` →writes_to `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=PUT /api/books/{id}**: `PUT /api/books/{id}` →routes `BooksEditDeleteFunctions.EditBook` →calls `BookMutations.UpdateAsync` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=DELETE /api/books/{id}**: `DELETE /api/books/{id}` →routes `BooksEditDeleteFunctions.DeleteBook` →calls `BookMutations.DeleteAsync` →reads_from `Book` — reaches 1 data node(s): Book

## Entry points owned by a slice (ADR-0026)

- 7 owned, 0 not owned

## Entry points reaching data (for review)

- 5 of 5 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=target verdict=pass failures=0 entry_points=5 reaching_data=5 enriched_edges=72

# Graph check: BookCatalog

- Commit: `f35705ebc7fe59f423a3667081564c4fb0ae0556` · analyzed 2026-12-30T11:02:55.488Z
- Languages: csharp · frameworks: Azure Functions, ASP.NET Core, Entity Framework Core
- 118 nodes, 142 edges, 3 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 5 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | **0** | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 2 | bounded contexts |
| `flow` | 6 | business flows → slice anchors |
| `step` | 20 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 38 | dependency resolution |
| `reads_from` | 7 | data access (read) |
| `writes_to` | 6 | data access (write) |
| `routes` | 5 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 6 | domain → flow |
| `flow_step` | 20 | flow → step |

## All node types

`method` 41, `step` 20, `class` 15, `file` 13, `function` 9, `flow` 6, `endpoint` 5, `config` 4, `command` 2, `domain` 2, `table` 1

## All edge types

`contains` 41, `calls` 38, `flow_step` 20, `depends_on` 13, `reads_from` 7, `writes_to` 6, `contains_flow` 6, `routes` 5, `configures` 4, `validates` 1, `cross_domain` 1
