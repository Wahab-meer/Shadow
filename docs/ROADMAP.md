# SHADOW Greenfield Roadmap

SHADOW is a new Windows desktop AI companion, designed independently from all previous SHADOW work. Stonic AI is the user's chosen reference for product behavior, supported workflows, and practical PC requirements. No old SHADOW code, design, interface, features, or architecture may be reused.

A stage is complete only when its implementation and verification evidence are recorded.

## Stage 0 — Clean project foundation
- [x] Confirm the current repository: Wahab-meer/Shadow
- [x] Record public visibility and proprietary licensing direction
- [x] Explicitly prohibit use of all legacy SHADOW assets
- [ ] Remove/replace conflicting legacy-recovery documentation
- [ ] Establish product requirements from current Stonic AI public documentation
- [x] Define original SHADOW branding, UI, and architecture

## Stage 1 — Product parity specification

**Current implementation note:** The `foundation/windows-desktop-shell` branch contains a first WPF shell and a Windows build workflow. This is not voice functionality or feature parity; the first CI build still needs to be observed and reviewed.
- [ ] Desktop character/companion presence and configurable personality
- [ ] Natural two-way voice conversation and text chat
- [ ] Push-to-talk global hotkey and optional hands-free mode
- [ ] Persistent, user-visible and editable local memory
- [ ] Skills for everyday PC assistance
- [ ] Optional proactive awareness with clear privacy controls
- [ ] Settings for voice, model/provider, character, permissions, and behavior
- [ ] PC actions such as opening apps, finding files, and browser lookups
- [ ] Clear stop/cancel controls, task visibility, and permission prompts

## Stage 2 — Lightweight Windows application
- [ ] Build a native Windows 10/11 x64 desktop installer
- [ ] Keep the UI and resident background footprint modest
- [ ] Use cloud AI for inference so a dedicated GPU is not required
- [ ] Keep local actions and user-controlled memory on the PC
- [ ] Detect microphone/network availability and explain missing prerequisites
- [ ] Ensure standard install, launch, resize, minimize, close, update, repair, and uninstall flows

## Stage 3 — Voice and conversation
- [ ] Implement streaming conversational pipeline
- [ ] Implement speech recognition and natural speech output
- [ ] Support Urdu, Roman Urdu, English, and mixed-language input as provider capabilities allow
- [ ] Implement hotkey push-to-talk and interruption/cancellation
- [ ] Test audio device changes, silence, noise, and network interruptions

## Stage 4 — Character, memory, and awareness
- [ ] Character identity, name, voice, and personality settings
- [ ] Local memory with view/edit/delete/pause controls
- [ ] Contextual recall and follow-up conversations
- [ ] Optional proactive awareness, off by default until explicitly enabled
- [ ] Transparent privacy indicators and data controls

## Stage 5 — Everyday PC skills
- [ ] Open applications and websites by voice
- [ ] Find and open files with user permission
- [ ] Play/control browser media where supported
- [ ] Basic system status explanations
- [ ] Approval gates for destructive, sensitive, or consequential actions
- [ ] Visible action history, stop button, and Esc cancellation

## Stage 6 — Compatibility and release
- [ ] Test clean install on Windows 10 and Windows 11 x64
- [ ] Test 4GB RAM baseline and 8GB+ reference systems
- [ ] Measure idle and active RAM/CPU usage
- [ ] Verify operation without a dedicated GPU
- [ ] Publish signed/versioned installer, checksums, and release notes
- [ ] Verify upgrade, repair, rollback, and uninstall

## Release gate

Do not claim parity, compatibility, or readiness until each advertised feature has an implementation and repeatable test evidence. Website requirements are a starting point, not proof that SHADOW already works.
