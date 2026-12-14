# SHADOW Architecture

This document describes the target architecture for the clean rebuild. The current codebase contains only the .NET 8 WPF desktop shell and navigation; the services below are planned unless explicitly marked implemented in the feature register.

## Layers
- **Desktop shell (started):** WPF window, navigation, visual theme and startup.
- **Application layer:** use cases, view models, settings and conversation orchestration.
- **Orchestrator (planned):** interprets user intent, selects skills/agents, manages context, requests approvals and coordinates results.
- **Specialist agents (planned):** focused capabilities such as programming, browser operations, file workflows, voice and creative production.
- **Capability services (planned):** model providers, speech providers, memory/data storage, browser adapters, device adapters and OS integration.
- **Policy and approval layer (required before consequential actions):** permissions, user confirmation, action previews, cancellation, audit events and safety boundaries.
- **Persistence layer (planned):** versioned settings, conversation data, encrypted sensitive records, backup and recovery.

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

## Initial implementation
The first branch establishes a WPF shell, theme resources, navigation and a standard-user application manifest. It intentionally does not yet connect to an AI provider or execute computer actions.

## Verification gates
Each service must have unit tests. Orchestrated workflows need integration tests. OS/browser actions need permission, cancellation, failure and recovery tests. Release builds and installer behavior must be verified on Windows.
