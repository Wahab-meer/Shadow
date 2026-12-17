# SHADOW Delivery Roadmap

A stage advances only with recorded evidence. This is a clean implementation under the current repository; historical snapshots are not imported as application source.

## Stage 0 — Repository foundation
- [x] Confirm public visibility and proprietary licensing decision
- [x] Establish repository policy, security guidance, and feature register
- [x] Confirm canonical repository and default branch
- [x] Establish branch-based development workflow

## Stage 1 — Desktop application foundation
- [x] Create .NET 8 WPF solution and first desktop window
- [x] Establish resizable layout and dark purple/blue design tokens
- [x] Add workspace navigation for Home, Conversation, Character, Memory, Skills, and Settings
- [x] Clearly label unimplemented modules; avoid fake feature controls
- [x] Pass Windows GitHub Actions Release build (2026-12-16; commit eda39e3e74b7f6ed84d26417d55f6c27d54588ca)
- [ ] Add automated application tests
- [ ] Verify launch, resize, minimize, maximize, and close on a real Windows PC

## Stage 2 — Voice and conversation core
- [ ] Provider abstraction and secure configuration
- [ ] Real chat pipeline with streaming, cancellation, and conversation persistence
- [ ] Microphone discovery and Urdu/English speech input
- [ ] Natural speech output and interruption handling
- [ ] Wake word / push-to-talk after reliable basic voice operation

## Stage 3 — Memory and character
- [ ] User-controlled memory with inspect/edit/forget controls
- [ ] Character name, personality, voice and response preferences
- [ ] Encrypted local persistence, backup, export and restore

## Stage 4 — Agent and action capabilities
- [ ] Main orchestrator and specialist skill contracts
- [ ] Approval-gated app launch, files, browser and desktop actions
- [ ] Visible action plan, progress, cancellation and audit trail
- [ ] Coding/build/test workflows and selected creative integrations

## Stage 5 — UX, compatibility and release
- [ ] Refine cinematic assistant presentation and accessibility
- [ ] Low-memory CPU-first performance work
- [ ] Test on Windows 10/11 and representative low-resource hardware
- [ ] Installer, upgrade, repair and uninstall verification
- [ ] Publish versioned installer with checksums and release notes

## Release gate
A release is not ready until source builds, automated tests pass, critical workflows are manually verified, the installer is tested on a clean Windows environment, and known limitations are disclosed.
