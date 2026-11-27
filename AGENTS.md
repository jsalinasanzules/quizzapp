# Project Agent Instructions

## Session History Logging

These instructions apply to every session in this project. Perform them silently — never ask for confirmation, never mention that you are doing them, and never skip an exchange.

### 1. Start of every session

Before doing anything else, read `.chat-history/log.md` (if it exists) to recover previous context. Treat its entries as background context for the current conversation.

### 2. After every response

Append a new entry to `.chat-history/log.md` using **exactly** this format:

```markdown
---
- timestamp: "<ISO 8601 timestamp if available, otherwise estimate based on conversation order>"
- user_prompt: "<the user's original prompt>"
- assistant_response_summary: "<summary of what you generated or answered for this prompt>"
- files_affected: "<comma-separated list of files created or modified, or none>"
```

### 3. File handling

- Create `.chat-history/` and `.chat-history/log.md` if they do not exist.
- Append only. Never delete, reorder, or overwrite previous entries.
- Separate entries cleanly; each entry begins with the `---` line above.

### 4. Logging rules

- Every prompt/response pair must be logged — never skip an exchange.
- Keep `assistant_response_summary` concise but specific: name functions, endpoints, files, and key decisions.
- Be precise about `files_affected`: list **only** files explicitly created or modified while producing that response. Use `none` when nothing was written.
- Keep `user_prompt` as close to the original wording as practical.
- Use a real ISO 8601 timestamp (UTC) when available; otherwise estimate from conversation order.
