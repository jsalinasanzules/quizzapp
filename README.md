# FSL Quiz App

Full-stack quiz application for the FSL assessment.

## Initial stack
- ASP.NET Core Web API (.NET 10)
- React + TypeScript + Vite
- Supabase PostgreSQL and Supabase Auth
- xUnit backend tests

## Backend

The backend lives in `backend/` and requires .NET 10 SDK.

```sh
dotnet build backend/FslQuiz.slnx
dotnet test backend/FslQuiz.slnx
dotnet run --project backend/src/FslQuiz.Api
```

`GET /health` returns `{"status":"Healthy","service":"FslQuiz.Api"}`. Configuration placeholders for Supabase/PostgreSQL are empty; no credentials or database connection are required yet. See [BE-001](docs/tasks/BE-001-backend-foundation.md).

### Database setup

The backend uses EF Core with Npgsql. Set the real Supabase PostgreSQL connection string only in a local environment or secret store; never commit it.

```sh
export ConnectionStrings__DefaultConnection="Host=<host>;Port=5432;Database=postgres;Username=postgres;Password=<password>;SSL Mode=Require;Trust Server Certificate=true"
dotnet ef database update --project backend/src/FslQuiz.Api --startup-project backend/src/FslQuiz.Api
```

For setup without database credentials, use the idempotent SQL script in [docs/database/README.md](docs/database/README.md). The API starts without a database connection while `ConnectionStrings:DefaultConnection` is unset.

## Development agents
This repository includes a small OpenCode setup:
- **Orchestrator** — primary agent and user-facing coordinator.
- **Backend** — API, domain, persistence, and backend tests.
- **Frontend** — React UI and API integration.
- **Tester** — independent verification and regression testing.

The Orchestrator is configured as the default agent in `opencode.jsonc`.

## Project documentation
- [Project context](docs/project-context.md)
- [Architecture overview](docs/architecture/overview.md)
- [Initial architecture decision](docs/decisions/ADR-001-initial-architecture.md)
- [Backend foundation decision](docs/decisions/ADR-002-backend-foundation.md)
- [Task index](docs/tasks/README.md)
- [Project status](docs/project-status.md)

## Current phase
BE-001 foundation is complete and verified. BE-002 EF Core data model and initial migration are implemented and undergoing final verification; quiz feature work and frontend remain not started.

## Session history
Project instructions are in [AGENTS.md](AGENTS.md). The append-only session log is [`.chat-history/log.md`](.chat-history/log.md).
