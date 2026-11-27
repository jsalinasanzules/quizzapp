# Supabase PostgreSQL Setup

BE-002 adds the initial EF Core schema. The migration and SQL script do not apply themselves; credentials are never stored in this repository.

## Environment variables

Set `ConnectionStrings__DefaultConnection` to a Supabase PostgreSQL connection string:

```sh
export ConnectionStrings__DefaultConnection="Host=<host>;Port=5432;Database=postgres;Username=<user>;Password=<password>;SSL Mode=Require;Trust Server Certificate=true"
```

The API also reads the existing `Supabase:Url`, `Supabase:JwtIssuer`, and `Supabase:JwtAudience` configuration keys, but these are not used by EF Core yet.

## Apply with EF Core

With real credentials available locally:

```sh
dotnet ef database update \
  --project backend/src/FslQuiz.Api \
  --startup-project backend/src/FslQuiz.Api
```

Do not run `dotnet ef database update` with the placeholder connection; it will not reach a PostgreSQL server.

## Apply in the Supabase SQL editor

1. Open the Supabase project.
2. Open **SQL Editor**.
3. Create a new query.
4. Paste [initial-schema.sql](initial-schema.sql).
5. Run the script.

The generated script is idempotent and creates the EF migration history table, initial tables, foreign keys, and indexes. A live migration application is intentionally deferred until real credentials and a target project are available.
