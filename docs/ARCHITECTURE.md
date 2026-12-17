# SHADOW Architecture

This document describes the clean rebuild architecture. The current implementation includes the WPF shell, provider-neutral chat and agent contracts, an OpenAI-compatible streaming chat client, DPAPI-protected provider settings and encrypted local conversation history. Only the Conversation Agent is currently registered in the desktop app; other capabilities remain planned.

## Layers
- **Desktop shell (implemented foundation):** WPF window, navigation, visual theme, AI Chat page, provider Settings page, short-request provider connection test and confirmed history-clear action.
- **Core contracts (implemented):** chat message/request/response models, IChatClient, IAgent, AgentRegistry and AgentOrchestrator.
- **Conversation agent (implemented first agent):** the chat UI sends requests through the orchestrator to a registered Conversation Agent, which calls the configured chat provider and streams tokens to the UI.
- **Provider adapter (implemented foundation):** OpenAI-compatible chat-completions HTTP client using server-sent events, URL validation, cancellation tokens and response parsing.
- **Voice pipeline (in progress):** provider-neutral voice contracts, OpenAI-compatible multipart audio transcription and WAV speech synthesis, plus a core orchestration service that transcribes a recording, sends the transcript and chat history to the configured chat client, then synthesizes the assistant response. Microphone capture, playback, device recovery, UI integration, provider compatibility and live Urdu quality verification are not implemented yet.
- **Provider settings (implemented):** API base URL, model and API key; key is encrypted using Windows DPAPI CurrentUser before local persistence.
- **Conversation persistence (implemented first slice):** completed user/assistant exchanges are stored in a DPAPI-encrypted local file, capped at 200 messages, restored on startup and cleared only after confirmation. This is chat history, not semantic long-term memory.
- **Universal orchestrator expansion (planned):** intent classification, specialist skill selection, agent handoffs, progress tracking and policy checks.
- **Specialist agents (planned):** programming, browser operations, file workflows, voice and creative production.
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
Windows CI run #210 completed successfully: Release build and all 23 tests passed (19 core/voice tests and 4 DPAPI storage tests). That run emitted 2 xUnit analyzer warnings in a multipart test; the follow-up commit removes them and awaits fresh CI. The WPF UI, microphone and speaker, provider test against a real account and history restore/clear interactions still require manual runtime verification on Windows.

## Planned next
Expand the orchestrator with intent-based skill routing and specialist agents, after manually verifying the current WPF flows on Windows.
