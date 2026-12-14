# SHADOW Architecture

This document describes the clean rebuild architecture. The current implementation includes the WPF shell, a provider-neutral core library, an OpenAI-compatible streaming chat client, DPAPI-protected provider settings and encrypted local conversation history. The broader agent, voice and computer-control capabilities remain planned.

## Layers
- **Desktop shell (implemented foundation):** WPF window, navigation, visual theme, AI Chat page, provider Settings page, short-request provider connection test and confirmed history-clear action.
- **Core contracts (implemented):** chat message/request/response models and the IChatClient abstraction.
- **Provider adapter (implemented foundation):** OpenAI-compatible chat-completions HTTP client using server-sent events, URL validation, cancellation tokens and response parsing.
- **Provider settings (implemented):** API base URL, model and API key; key is encrypted using Windows DPAPI CurrentUser before local persistence.
- **Conversation persistence (implemented first slice):** completed user/assistant exchanges are stored in a DPAPI-encrypted local file, capped at 200 messages, restored on startup and cleared only after confirmation. This is chat history, not semantic long-term memory.
- **Orchestrator (planned):** interprets user intent, selects skills/agents, manages context, requests approvals and coordinates results.
- **Specialist agents (planned):** focused capabilities such as programming, browser operations, file workflows, voice and creative production.
- **Policy and approval layer (required before consequential actions):** permissions, user confirmation, action previews, cancellation, audit events and safety boundaries.
- **Long-term memory and recovery (planned):** user-controlled semantic memory, backup, export and recovery.

## Architectural constraints
1. Keep UI, orchestration, provider integrations and OS actions separate.
2. Expose computer-control operations through narrow, typed interfaces.
3. Require approval for consequential actions such as deleting files, installing software, publishing content or changing system settings.
4. Degrade gracefully when microphone, GPU, network or optional providers are unavailable.
5. Make online/offline provider choice explicit and observable.
6. Keep secrets out of source control and logs.
7. Prefer low-memory and CPU-capable paths; do not require a dedicated GPU.
8. Treat every external integration as optional and report unavailable dependencies clearly.
9. Record action outcomes; never report success before the underlying operation confirms it.

## Verification
Windows CI run #113 completed successfully: Release build succeeded with 0 compiler warnings and all 13 tests passed (9 core chat tests and 4 DPAPI storage tests). The WPF UI, provider test against a real account and history restore/clear interactions still require manual runtime verification on Windows.

## Planned next
Manually verify the WPF flows on Windows, then build user-controlled semantic memory and recovery, followed by the orchestrator and specialist-agent contracts.
