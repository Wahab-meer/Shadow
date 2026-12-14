# SHADOW Delivery Roadmap

A stage advances only with recorded evidence. This is a clean rebuild because the previous complete source and project archives are unavailable.

## Stage 0 — Repository foundation
- [x] Confirm public visibility and proprietary licensing decision
- [x] Establish repository policy, security guidance, and feature register
- [x] Establish development branch and draft pull request workflow

## Stage 1 — Desktop application foundation
- [x] Create a new .NET 8 WPF solution and Windows application project
- [x] Add initial dark command-center shell and section navigation
- [x] Add Windows CI Release build
- [x] Add SHADOW.Core automated tests (7 passing)
- [x] Pass Windows Release build with zero warnings
- [ ] Run the app on Windows and verify startup, layout, navigation and resize behavior

## Stage 2 — Core assistant
- [x] Add provider-neutral chat contracts and OpenAI-compatible HTTP client
- [x] Add provider settings UI and DPAPI-protected API key storage
- [~] Add initial non-streaming AI Chat UI with in-session context (build passed; live provider/UI manual verification pending)
- [ ] Add live provider connectivity diagnostics and actionable error states
- [ ] Add streaming, cancellation and persistent conversation history
- [ ] Add explicit online/offline provider selection and local model integration
- [ ] Add local encrypted memory, backup and recovery

## Stage 3 — Voice and language
- [ ] Urdu-script, Roman Urdu, English and mixed-language input handling
- [ ] Speech recognition and natural Urdu/English speech output
- [ ] Microphone discovery, device switching and graceful no-microphone mode
- [ ] Wake word as an optional service

## Stage 4 — Orchestrator and specialist agents
- [ ] Define typed agent/skill contracts and orchestrator
- [ ] Add coding, research, file, browser and creative specialist agents
- [ ] Add task progress, cancellation, audit trail and recovery

## Stage 5 — Computer and connected services
- [ ] Add permissioned desktop and browser actions
- [ ] Add safe file operations and software installation workflow
- [ ] Add external services and device integrations incrementally

## Stage 6 — Quality, compatibility and release
- [ ] Add integration and workflow tests for end-to-end capabilities
- [ ] Test Windows 11 x64 on low-resource and representative ordinary PCs
- [ ] Verify installer, upgrade, repair and uninstall on a clean Windows machine
- [ ] Publish only verified installers with release notes and checksums

## Release gate
A release is not ready until source builds, automated tests pass, critical workflows are manually verified, the installer is tested on a clean Windows environment, and known limitations are disclosed.
