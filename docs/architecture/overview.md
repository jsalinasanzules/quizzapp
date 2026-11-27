# Initial Architecture Overview

## System shape

```text
React + TypeScript + Vite
          |
          | HTTPS / JSON
          v
ASP.NET Core Web API (.NET 10)
          |
          +------ Supabase Auth (JWT validation)
          |
          +------ Supabase PostgreSQL
          |
          +------ BackgroundService + Channel
                         |
                         v
                Simulated email sender
```

## Responsibilities
- **Frontend:** renders role-appropriate screens and calls the API. It does not own authorization, scoring, correct answers, or explanations.
- **API:** validates identity and permissions, owns quiz rules and scoring, persists attempts, and returns results.
- **Supabase Auth:** authenticates users. The API validates access tokens and maps authenticated users to application profiles and roles.
- **PostgreSQL:** stores profiles, quizzes, questions, options, attempts, submitted answers, and notification records.
- **Notification worker:** processes queued completion notifications independently of the submit request.

## Initial domain model
- `profiles`: user identity and application role.
- `quizzes`: quiz metadata and creator ownership.
- `questions`: question text and ordering within a quiz.
- `options`: answer options, including the correct-answer marker, accessible only through protected backend logic.
- `attempts`: participant, quiz, timestamps, status, score, and percentage.
- `attempt_answers`: submitted option and evaluated result per question.
- `notifications`: completion-email payload/status and processing timestamps.

This is a starting model. Confirm constraints, relationships, indexes, and migration details during implementation.

## Quiz submission flow
1. Participant requests a quiz. The API returns questions and options without correct-answer flags or explanations.
2. Participant starts an attempt. The API creates an in-progress attempt.
3. Participant submits answers. The API validates the attempt, calculates the score, stores answer-level results, and completes the attempt in a transaction.
4. After successful persistence, the API queues a completion notification.
5. A background worker processes the notification and records its status. Notification failure does not invalidate the completed attempt.
6. The API returns the score, percentage, per-question feedback, explanations, and performance message to the participant.

## Security boundaries
- All role and ownership checks are enforced by the API.
- Correct answers and explanations are returned only after submission and only to authorized callers.
- The frontend contains only public configuration. Server secrets remain in backend environment variables.
- Supabase service-role credentials must never be committed or sent to the browser.

## Implemented backend foundation (BE-001)

```text
backend/
  FslQuiz.slnx
  src/FslQuiz.Api/          # ASP.NET Core minimal API, net10.0
    Program.cs
    Endpoints/HealthEndpoints.cs
    appsettings.json        # placeholder config only
  tests/FslQuiz.Api.Tests/  # xUnit + WebApplicationFactory
```

- `GET /health` returns `{"status":"Healthy","service":"FslQuiz.Api"}` as `application/json`.
- Configuration placeholders exist for the future database and auth work: `ConnectionStrings:DefaultConnection`, `Supabase:Url`, `Supabase:JwtIssuer`, `Supabase:JwtAudience`. They are empty; no connection is opened at startup.
- EF Core, entities, migrations, authentication middleware, and quiz domain features are not implemented yet.
- Details: [BE-001](../tasks/BE-001-backend-foundation.md) and [ADR-002](../decisions/ADR-002-backend-foundation.md).

## Persistence foundation (BE-002)

- `AppDbContext` contains `Profile`, `Quiz`, `Question`, `Option`, `Attempt`, `AttemptAnswer`, and `Notification` entity sets.
- Per-entity configurations define keys, required lengths, explicit relationships/delete behavior, enum string storage, and indexes.
- `AddPersistence` registers Npgsql with `ConnectionStrings:DefaultConnection` and a non-connecting local placeholder until a real string is configured.
- An initial EF migration and idempotent Supabase SQL script are available without applying to a live database.
- Model/schema tests inspect the EF metadata and generated create script without opening PostgreSQL.

## Architecture status
Initial baseline plus the verified backend foundation (BE-001) and EF Core persistence foundation (BE-002). Any material change must be discussed with the user and recorded in a decision record.
