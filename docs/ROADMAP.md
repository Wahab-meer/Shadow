# SHADOW Delivery Roadmap

A stage advances only with recorded evidence. This is a clean rebuild because the previous complete source and project archives are unavailable.

## Stage 0 — Repository foundation
- [x] Confirm public visibility and proprietary licensing decision
- [x] Establish repository policy, security guidance, and feature register
- [x] Establish development branch and draft pull request workflow

## Stage 1 — Desktop application foundation
- [x] Create a new .NET 8 WPF solution and Windows application project
- [x] Add initial dark command-center shell and section navigation
- [x] Update project records to distinguish implemented shell from planned features
- [ ] Pass Windows Release build in GitHub Actions
- [ ] Run the app on Windows and verify startup, layout, navigation and resize behavior
- [ ] Add automated test project and baseline checks

## Stage 2 — Core assistant
- [ ] Settings and secure provider configuration
- [ ] Functional AI chat with streaming, cancellation and conversation history
- [ ] Provider abstraction and explicit online/offline capability status
- [ ] Local encrypted memory, backup and recovery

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
- [ ] Automated unit, integration and workflow tests
- [ ] Test Windows 11 x64 on low-resource and representative ordinary PCs
- [ ] Verify installer, upgrade, repair and uninstall on a clean Windows machine
- [ ] Publish only verified installers with release notes and checksums

## Release gate
A release is not ready until source builds, automated tests pass, critical workflows are manually verified, the installer is tested on a clean Windows environment, and known limitations are disclosed.
