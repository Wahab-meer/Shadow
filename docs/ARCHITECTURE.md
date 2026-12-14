# SHADOW Architecture Direction

This is the intended direction, not a description of verified code. Revise it after auditing the imported source.

## Intended shape
- **Desktop shell:** Windows UI, navigation, settings, accessibility, diagnostics.
- **Orchestrator:** interprets user intent, selects skills/agents, manages context, and coordinates results.
- **Specialist agents:** focused capabilities such as programming, browser operations, file workflows, voice, and creative production.
- **Capability services:** model providers, speech providers, memory/data storage, browser adapters, device adapters, and OS integration.
- **Policy and approval layer:** permissions, user confirmation, action previews, cancellation, audit events, and safety boundaries.
- **Persistence layer:** versioned settings, conversation data, encrypted sensitive records, backup, and recovery.

## Architectural constraints
1. Separate UI, orchestration, provider integrations, and OS actions.
2. Expose computer-control operations through narrow, typed interfaces.
3. Require approval for consequential actions such as deleting files, installing software, publishing content, or changing system settings.
4. Degrade gracefully when microphone, GPU, network, or optional providers are unavailable.
5. Make online/offline provider choice explicit and observable.
6. Keep secrets out of source control and logs.
7. Prefer low-memory and CPU-capable paths; do not require a dedicated GPU universally.
8. Preserve existing code and public interfaces during migration unless a documented change is approved.

## Audit gate
Inventory the existing solution/projects, target frameworks, dependencies, app entry points, persistence, UI navigation, tests, packaging, and known defects before refactoring.
