# ADR-001: Initial Application Architecture

- **Status:** Accepted as the initial project baseline
- **Date:** 2026-11-27

## Context
The FSL assessment requires a quiz API with secure answer handling, attempt history, scoring, asynchronous completion notification, and automated tests. The user also wants a frontend included.

## Decision
Start with:
- ASP.NET Core Web API on .NET 10.
- React + TypeScript + Vite frontend.
- Supabase PostgreSQL for persistent data.
- Supabase Auth for authentication, with JWT validation in the API.
- EF Core for backend data access where appropriate.
- A .NET BackgroundService and Channel for simulated asynchronous email delivery.
- xUnit for backend unit tests.

Use a simple four-agent development workflow: one primary Orchestrator delegates bounded tasks to Backend, Frontend, and Tester specialists. Do not introduce a manager hierarchy or nested delegation for this project.

## Consequences
- Business rules, authorization, and scoring remain in the backend.
- Quiz-taking responses must not expose correct answers or explanations before submission.
- Notification processing is independent of quiz submission success.
- The application can be developed and tested in small increments.
- The architecture can be revised through a follow-up ADR if requirements or implementation evidence justify it.

## Alternatives not selected
- A larger multi-level agent hierarchy was rejected as unnecessary for this project's scope.
- Client-side scoring or direct client access to privileged database credentials was rejected for security and correctness reasons.
