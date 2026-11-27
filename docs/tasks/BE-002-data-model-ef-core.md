# BE-002: Data Model, EF Core, and Initial Migration

- **ID:** BE-002
- **Title:** Data model, EF Core DbContext, and initial migration
- **Status:** Completed
- **Assigned agent:** Backend (implementation), Tester (verification), Orchestrator (review)
- **Created:** 2026-11-27
- **Updated:** 2026-11-27

## Objective

Add the EF Core persistence foundation for Supabase PostgreSQL: a DbContext, the initial domain entities and relationships, entity configurations, and an initial migration that can be applied to Supabase.

## Description

Implement the initial relational model for profiles, quizzes, questions, options, attempts, attempt answers, and notifications. Configure keys, indexes, string lengths, enum storage, delete behavior, and PostgreSQL column types. Register the DbContext with the placeholder connection string. Generate the initial EF Core migration and an idempotent SQL script suitable for the Supabase SQL editor. Add model/schema tests that run without a live database.

In scope:

- `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4 and EF Core design tooling.
- Domain entities and enums.
- `AppDbContext` plus per-entity configurations.
- DbContext registration and design-time factory.
- Initial migration and generated SQL script.
- Model/schema tests.
- Environment-variable and Supabase setup documentation.

Out of scope:

- Auth/JWT middleware, quiz endpoints, scoring logic, notification worker, seed data.
- Applying the migration to a live Supabase project (no credentials available).
- Live PostgreSQL integration tests (Docker unavailable in this environment).

## Acceptance Criteria

- [x] API project references `Npgsql.EntityFrameworkCore.PostgreSQL` 10.0.4.
- [x] Entities exist for `Profile`, `Quiz`, `Question`, `Option`, `Attempt`, `AttemptAnswer`, `Notification`.
- [x] Relationships and delete behavior are configured explicitly.
- [x] Unique indexes exist for `Profile.SupabaseUserId`, `Question(QuizId, Order)`, `Option(QuestionId, Order)`, `AttemptAnswer(AttemptId, QuestionId)`, and `Notification.AttemptId`.
- [x] Enums are stored as strings with bounded lengths.
- [x] `AppDbContext` is registered through a persistence extension using `ConnectionStrings:DefaultConnection`, with a safe placeholder when unset; startup never connects to PostgreSQL.
- [x] An initial migration exists under `Persistence/Migrations`.
- [x] An idempotent SQL script exists at `docs/database/initial-schema.sql` for the Supabase SQL editor.
- [x] Model/schema tests pass without a live database.
- [x] Build and tests pass; implementation and verification reruns completed.
- [x] Environment variables and Supabase steps are documented.

## Files Affected

- `backend/src/FslQuiz.Api/Domain/Entities/*.cs`
- `backend/src/FslQuiz.Api/Domain/Enums/*.cs`
- `backend/src/FslQuiz.Api/Persistence/AppDbContext.cs`
- `backend/src/FslQuiz.Api/Persistence/AppDbContextFactory.cs`
- `backend/src/FslQuiz.Api/Persistence/Configurations/*.cs`
- `backend/src/FslQuiz.Api/Persistence/Extensions/ServiceCollectionExtensions.cs`
- `backend/src/FslQuiz.Api/Persistence/Migrations/*`
- `backend/src/FslQuiz.Api/Program.cs`
- `backend/src/FslQuiz.Api/FslQuiz.Api.csproj`
- `backend/src/FslQuiz.Api/appsettings.json`
- `backend/tests/FslQuiz.Api.Tests/**`
- `.config/dotnet-tools.json`
- `docs/database/initial-schema.sql`
- Task/docs files updated by Orchestrator.
- `docs/database/README.md`
- `README.md`
- `docs/project-status.md`
- `docs/architecture/overview.md`

## Implementation Notes and Decisions

- IDs are GUIDs generated in the application.
- Timestamps use `DateTimeOffset` (PostgreSQL `timestamp with time zone`).
- Enums are persisted as strings.
- Notifications are one-to-one with attempts (unique `AttemptId`).
- The DbContext uses a placeholder connection string when `ConnectionStrings:DefaultConnection` is empty, so the app builds and tests run without credentials; EF does not open a connection until a query/migration is executed.
- A design-time factory reads `ConnectionStrings__DefaultConnection` for migration commands.
- Docker is unavailable, so no Testcontainers test; schema is verified by inspecting the EF model and the generated create script.
- Deferred: live Supabase migration application and integration tests.

## Tests Executed

| Command | Result | Notes |
| --- | --- | --- |
| `dotnet build backend/FslQuiz.slnx` | Passed | Build succeeded with 0 warnings and 0 errors. |
| `dotnet test backend/FslQuiz.slnx` | Passed | 11 passed, 0 failed, 0 skipped. |
| `dotnet ef database update` against Supabase | Not run | Requires real credentials; deferred |
| `dotnet ef migrations script --idempotent --project backend/src/FslQuiz.Api --startup-project backend/src/FslQuiz.Api --output docs/database/initial-schema.sql` | Passed | Generated `docs/database/initial-schema.sql`. |
| `dotnet ef migrations list --project backend/src/FslQuiz.Api --startup-project backend/src/FslQuiz.Api` | Passed with placeholder | Migration `20261127204116_InitialCreate` discovered; EF attempted the placeholder localhost connection and continued without live database state. |

## Remaining Work and Next Steps

- Follow-up: apply script/migration to Supabase and add live integration tests when credentials/Docker are available.
- Next: BE-003 authentication and authorization.
