# FSL Quiz App — Project Context

## Purpose
Build a full-stack quiz application for the FSL assessment, including an API and a user-facing web frontend.

## Product roles
- **Administrator:** manages users, roles, quizzes, and global statistics.
- **Quiz Creator:** manages owned quizzes, including questions, options, correct answers, and explanations.
- **Participant:** takes quizzes and reviews their own attempts, history, and progress.

These are application roles, separate from the AI development agents.

## Core capabilities
- List quizzes and questions/options without revealing correct answers or explanations before submission.
- Create and manage quizzes, questions, options, correct answers, and explanations according to role permissions.
- Start attempts, submit answers, and receive scores, per-question details, explanations, and a performance message.
- Preserve every completed attempt so participants can retake quizzes and compare previous results.
- Provide attempt history, attempt details, and relevant statistics.
- Send a simulated completion email asynchronously. Submission must succeed even if notification delivery fails; notification status must be recorded.
- Seed at least two quizzes with at least five questions each.

## Technical baseline discussed
- Backend: ASP.NET Core Web API, .NET 10.
- Frontend: React + TypeScript + Vite.
- Data: Supabase PostgreSQL.
- Authentication: Supabase Auth, with JWT validation in the backend.
- Persistence: EF Core where appropriate.
- Asynchronous notification simulation: .NET BackgroundService with an in-process Channel.
- Backend tests: xUnit.

This is the agreed starting baseline, not permission to implement all features immediately. Record material changes as ADRs.

## Security and correctness
- Correct answers and explanations are server-side data and must not appear in quiz-taking responses before submission.
- The backend is authoritative for scoring, permissions, and final results.
- Never expose Supabase service-role credentials in the frontend.
- Enforce ownership and role permissions on the server, not only in the UI.
- Notification failures must not roll back a valid quiz submission.

## Delivery expectations
- Keep implementation understandable and appropriately scoped for an assessment.
- Prefer small, verifiable changes over unnecessary abstractions.
- Add tests for scoring, performance messages, authorization, and asynchronous notification behavior.
- Keep `.chat-history/log.md` append-only and non-empty for the final assessment ZIP.
