# SHADOW Architecture

This document describes the clean rebuild architecture. The current implementation includes the WPF shell, a small provider-neutral core library, a non-streaming OpenAI-compatible chat client, and DPAPI-protected provider settings. Other capabilities remain planned.

## Layers
- **Desktop shell (implemented foundation):** WPF window, navigation, visual theme, AI Chat page and provider Settings page.
- **Core contracts (implemented):** chat message/request/response models and the IChatClient abstraction.
- **Provider adapter (implemented foundation):** OpenAI-compatible chat-completions HTTP client with URL validation, cancellation token support and response parsing.
- **Provider settings (implemented):** API base URL, model and API key; key is encrypted using Windows DPAPI CurrentUser before local persistence.
- **Orchestrator (planned):** interprets user intent, selects skills/agents, manages context, requests approvals and coordinates results.
- **Specialist agents (planned):** focused capabilities such as programming, browser operations, file workflows, voice and creative production.
- **Policy and approval layer (required before consequential actions):** permissions, user confirmation, action previews, cancellation, audit events and safety boundaries.
- **Persistence layer (planned):** conversation history, encrypted memory, backup and recovery.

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
The current Windows CI Release build completed with zero warnings. The SHADOW.Core test project passed seven tests covering provider endpoint validation, local HTTP allowance, request authorization/endpoint and response parsing. The WPF UI and DPAPI settings still require manual runtime verification on Windows with a real provider account.

## Planned next
Add provider connectivity diagnostics, streaming and cancellation, persistent conversation history, then encrypted memory and the agent orchestration contracts.
