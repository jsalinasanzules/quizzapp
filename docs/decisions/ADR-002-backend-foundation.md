# ADR-002: Backend Foundation Layout and Health Check

- **Status:** Accepted
- **Date:** 2026-11-27
- **Related task:** [BE-001](../tasks/BE-001-backend-foundation.md)

## Context

The project needs an initial ASP.NET Core backend that builds and tests reproducibly before domain work starts. The agreed stack is .NET 10, ASP.NET Core Web API, Supabase PostgreSQL, EF Core, Supabase Auth, and xUnit. No real credentials are available yet, and quiz functionality is intentionally deferred.

## Decision

- Use a single solution `backend/FslQuiz.slnx` (SDK 10 default XML solution format) with:
  - API: `backend/src/FslQuiz.Api` (`Microsoft.NET.Sdk.Web`, `net10.0`).
  - Tests: `backend/tests/FslQuiz.Api.Tests` (xUnit, `Microsoft.AspNetCore.Mvc.Testing`).
- Keep the API in a minimal-hosting structure: `Program.cs`, `Endpoints/HealthEndpoints.cs`. No controllers, service layers, or repositories are introduced for the foundation.
- Implement `GET /health` as a plain minimal endpoint returning `{"status":"Healthy","service":"FslQuiz.Api"}` with `application/json`. Do not add ASP.NET Core health-check middleware yet; add it later only when DB/auth checks justify the extra configuration.
- Expose `public partial class Program { }` so integration tests can use `WebApplicationFactory<Program>`.
- Ship configuration placeholders only: `ConnectionStrings:DefaultConnection`, `Supabase:Url`, `Supabase:JwtIssuer`, `Supabase:JwtAudience`, all empty. Startup must not connect to a database.
- Defer `Npgsql.EntityFrameworkCore.PostgreSQL` and all EF Core setup to BE-002, once entities and migration requirements are known.

## Consequences

- The backend can be built and tested immediately without credentials or infrastructure.
- The health payload is small and stable, but must be changed deliberately if health-check middleware replaces it.
- BE-002 must add the EF Core provider, DbContext, entities, and migrations, and wire the connection string through environment variables or user-secrets.
- Authentication middleware and Supabase JWT validation remain a separate follow-up task.

## Alternatives not selected

- Controllers and layered abstractions were rejected at this stage as unnecessary for a single health endpoint.
- ASP.NET Core health-check middleware was deferred to avoid premature configuration without real checks.
- Adding the EF Core provider before entities was deferred to avoid an unused, version-sensitive dependency.
