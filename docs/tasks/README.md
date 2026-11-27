# Task Index

Central index of all project tasks. Detailed records live in this directory as `BE-###-*.md` (backend), `FE-###-*.md` (frontend), and `QA-###-*.md` (verification).

Status values: **Pending**, **In Progress**, **Blocked**, **Completed**.

| ID | Title | Status | Assigned agent | Updated |
| --- | --- | --- | --- | --- |
| [BE-001](BE-001-backend-foundation.md) | Backend foundation (solution, health check, tests) | Completed | Backend | 2026-11-27 |
| [BE-002](BE-002-data-model-ef-core.md) | Data model, EF Core DbContext, and initial migration | Completed | Backend | 2026-11-27 |

## Conventions

- Every task has a unique ID and a dedicated Markdown record created from [`TEMPLATE.md`](TEMPLATE.md).
- Records are updated whenever work starts, progresses, becomes blocked, or completes.
- `docs/project-status.md` is kept synchronized with this index.
- Task records must be self-contained: another tool or conversation should understand scope, decisions, evidence, and remaining work without reading chat history.
- Never delete a task record. Supersede or mark it Completed instead.
