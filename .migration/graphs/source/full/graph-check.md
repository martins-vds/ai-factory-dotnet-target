> source: microsoft/dotnet-modernization-for-beginners@b5a660551c75405a0a1e5ac7e7cdc06379b429c8 source_sha: b5a660551c75405a0a1e5ac7e7cdc06379b429c8

# Graph gate: source

- 126 nodes, 158 edges
- Edges added by harness enrichers: 58

## Required types (profile graph.require)

- node `table`: 1
- node `endpoint`: 10
- node `page`: 5
- edge `reads_from`: 6
- edge `writes_to`: 4
- edge `routes`: 28

## Data paths (slice specs data_paths)

- `bookcatalog-read` **endpoint=GET /Books/Index**: `GET /Books/Index` →routes `BooksController.Index` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-read` **endpoint=GET /Books/Details/{id}**: `GET /Books/Details/{id}` →routes `BooksController.Details` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=POST /Books/Create**: `POST /Books/Create` →routes `BooksController.Create` →writes_to `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=POST /Books/Edit**: `POST /Books/Edit` →routes `BooksController.Edit` →reads_from `Book` — reaches 1 data node(s): Book
- `bookcatalog-write` **endpoint=POST /Books/Delete/{id}**: `POST /Books/Delete/{id}` →routes `BooksController.DeleteConfirmed` →reads_from `Book` — reaches 1 data node(s): Book

## Entry points reaching data (for review)

- 15 of 15 pages/endpoints

## Gate

- PASS

AFS-RESULT gate=graph side=source verdict=pass failures=0 entry_points=15 reaching_data=15 enriched_edges=58

# Graph check: BookCatalog

- Commit: `b5a660551c75405a0a1e5ac7e7cdc06379b429c8` · analyzed 2026-12-28T19:15:57.755Z
- Languages: asax, config, csharp, cshtml, csproj, css, json, markdown, sln · frameworks: ASP.NET MVC, Entity Framework 6
- 126 nodes, 158 edges, 5 layers

## Required node types

| Type | Count | Needed for |
|---|---|---|
| `endpoint` | 10 | entry points for slices (HTTP) |
| `screen` | **0** | UI screens (ledger kind: ui) |
| `page` | 5 | UI pages (alternative to screen) |
| `table` | 1 | data capabilities and data-migration slices |
| `service` | **0** | service boundaries |
| `domain` | 4 | bounded contexts |
| `flow` | 11 | business flows → slice anchors |
| `step` | 40 | flow steps → capabilities |

## Required edge types

| Type | Count | Needed for |
|---|---|---|
| `calls` | 7 | dependency resolution |
| `reads_from` | 6 | data access (read) |
| `writes_to` | 4 | data access (write) |
| `routes` | 28 | UI/HTTP routing |
| `tested_by` | **0** | legacy test inventory |
| `contains_flow` | 14 | domain → flow |
| `flow_step` | 40 | flow → step |

## All node types

`step` 40, `method` 21, `file` 16, `flow` 11, `endpoint` 10, `config` 7, `class` 7, `page` 5, `domain` 4, `function` 3, `document` 1, `table` 1

## All edge types

`flow_step` 40, `routes` 28, `contains` 23, `depends_on` 14, `contains_flow` 14, `exports` 7, `calls` 7, `configures` 6, `reads_from` 6, `related` 5, `writes_to` 4, `cross_domain` 3, `documents` 1
