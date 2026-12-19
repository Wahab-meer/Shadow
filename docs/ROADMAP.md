# SHADOW Delivery Roadmap

Latest CI baseline: run #226 passed the Windows Release build and 23 automated tests. A stage advances only with recorded evidence. This is a clean rebuild because the previous complete source and project archives are unavailable.

## Stage 0 — Repository foundation
- [x] Confirm public visibility and proprietary licensing decision
- [x] Establish repository policy, security guidance, and feature register
- [x] Establish development branch and draft pull request workflow

## Stage 1 — Desktop application foundation
- [x] Create a new .NET 8 WPF solution and Windows application project
- [x] Add initial dark command-center shell and section navigation
- [x] Add Windows CI Release build
- [x] Add SHADOW.Core tests (13 passing) and DPAPI storage tests (4 passing)
- [x] Pass Windows Release build with zero compiler warnings
- [ ] Run the app on Windows and verify startup, layout, navigation and resize behavior

## Stage 2 — Core assistant and local conversation data
- [x] Add provider-neutral chat contracts and OpenAI-compatible streaming client
- [x] Add provider settings UI and DPAPI-protected API key storage
- [x] Add streamed AI Chat UI and cancellation control (automated tests pass; manual UI verification pending)
- [x] Add short-request provider connectivity diagnostic (build passed; live account test pending)
- [x] Add DPAPI-encrypted local conversation history, restore and confirmed clear action (4 storage tests pass)
- [ ] Add live provider verification with a real account key
- [ ] Add user-controlled semantic memory, backup and recovery
- [ ] Add explicit online/offline provider selection and local model integration

## Stage 3 — Voice and language
- [x] Add provider-neutral voice contracts, OpenAI-compatible transcription/speech adapter, and speech→chat→speech orchestration service (Windows CI run #226 passed)
- [~] Add Windows microphone capture, device enumeration and WAV playback adapter (implementation builds; Voice Studio wiring and physical-device verification remain pending)
- [ ] Add recording/playback controls, interruption and audio-device recovery
- [ ] Urdu-script, Roman Urdu, English and mixed-language input handling
- [ ] Speech recognition and natural Urdu/English speech output
- [ ] Microphone discovery, device switching and graceful no-microphone mode
- [ ] Wake word as an optional service

## Stage 4 — Orchestrator and specialist agents
- [x] Add typed agent contracts, registry and orchestrator dispatch; chat uses the Conversation Agent
- [ ] Add intent-based routing and specialist agent selection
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
