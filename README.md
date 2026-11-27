# FSL Quiz App

Full-stack quiz application for the FSL assessment.

## Initial stack
- ASP.NET Core Web API (.NET 10)
- React + TypeScript + Vite
- Supabase PostgreSQL and Supabase Auth
- xUnit backend tests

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
- [Project status](docs/project-status.md)

## Current phase
Agent and project-context setup. Application code and features have not been initialized yet.

## Session history
Project instructions are in [AGENTS.md](AGENTS.md). The append-only session log is [`.chat-history/log.md`](.chat-history/log.md).
