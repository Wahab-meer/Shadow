# SHADOW — New Architecture

This is a greenfield design direction. It is not based on previous SHADOW code, UI, features, or architecture. All implementation must be newly authored.

## Product model

A lightweight Windows desktop companion with a cloud-based conversational brain and local Windows capabilities. The desktop client should not require a dedicated GPU. Network connectivity is required for cloud AI features; local interface, settings, and permitted PC actions remain on the device.

## Proposed components

- **Windows desktop client:** Original interface, character presence, window lifecycle, tray/floating behavior, settings, diagnostics.
- **Conversation runtime:** Streaming text/voice sessions, interruption, turn management, provider abstraction.
- **Voice layer:** Microphone capture, speech recognition, speech synthesis, push-to-talk hotkey, device recovery.
- **Character layer:** User-defined identity, name, voice, and personality.
- **Memory service:** Local user-controlled memory, recall, editing, deletion, backup, and restore.
- **Skills runtime:** Small independently permissioned skills for application launch, file discovery, browser lookup, and media control.
- **Action broker:** Typed Windows operations, confirmation prompts, progress display, cancellation, and audit history.
- **Cloud gateway/provider adapter:** Model and speech-provider communication, timeouts, retries, usage/error reporting.
- **Privacy/security layer:** Local secret storage, data minimization, explicit awareness controls, and clear cloud data disclosure.

## Performance principles

1. Cloud inference avoids a dedicated GPU requirement.
2. Keep the resident client and UI lightweight; avoid bundling local large language models by default.
3. Load optional visual/voice capabilities only when needed.
4. Detect system resources and degrade gracefully rather than blocking installation.
5. Measure idle and active RAM/CPU use on 4GB and 8GB+ Windows systems.
6. Support Windows 10/11 x64 as the initial compatibility target, subject to actual testing.

## Safety and control

- Show what a skill is about to do before sensitive actions.
- Require confirmation for deleting or overwriting files, installing software, sending/publishing content, or changing system settings.
- Provide immediate stop and cancellation.
- Keep a visible record of actions.
- Screen/camera awareness must be optional, clearly indicated, and controllable.

## Implementation rule

No legacy SHADOW material may be used as a source, template, baseline, or design reference. Stonic AI's public product descriptions may inform the requested feature/compatibility target, but SHADOW's code, branding, artwork, and visual assets must be original.
