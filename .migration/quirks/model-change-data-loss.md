# Model changes drop and recreate the sample database

## Question
The source initializer inherits `DropCreateDatabaseIfModelChanges<ApplicationDbContext>`, which drops and recreates the database after a model change; should the target preserve this destructive behavior, replace it with a non-destructive schema migration, or do something else?

## Evidence
- Source: graph `class:shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:BookCatalogInitializer`; `shared-legacy-app/src/BookCatalog.Web/Models/ApplicationDbContext.cs:21-29` at `b5a660551c75405a0a1e5ac7e7cdc06379b429c8`
- Characterization: source-only (tier C); the initializer type explicitly uses `DropCreateDatabaseIfModelChanges` and `Seed` calls `SeedBooks`. Not runtime-characterized.
- Why it looks wrong: changing the model can erase persisted user data on startup; carrying this behavior into a persistent target store risks data loss.

## Impact
- Ledger capabilities: `catalog.startup.schema-initialization`
- Blocks: target implementation of persistent startup/schema initialization

## Options
1. Preserve exactly (drop/recreate on model change; pin a test)
2. Fix/replace (use explicit non-destructive migrations and record the approved divergence)
3. Other
