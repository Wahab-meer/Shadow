# SHADOW Delivery Roadmap

A stage advances only with recorded evidence. A checked box means the stated repository task was completed; it does not imply the desktop application is production-ready.

## Stage 0 — Repository foundation
- [x] Establish public repository and proprietary licensing decision
- [x] Add repository policy, security guidance, and feature register
- [ ] Verify GitHub repository settings and branch protections
- [ ] Confirm branch/PR workflow

## Stage 1 — Source recovery and audit
- [x] Search the user's Library for prior SHADOW source archives
- [x] Recover and inspect the December 7–8 Foundation, Online AI, Voice, and Unified development snapshots
- [x] Record archive inventory, checksum, source layout, capabilities, and limitations
- [x] Preserve original Library archives unchanged
- [ ] Identify the exact source revision that produced the December 10 installed executable
- [ ] Compare candidate source snapshots with the installed-build crash and packaging evidence
- [ ] Compile candidate source on Windows with .NET 8 and record build output
- [ ] Create a reviewed source backup/branch before migration
- [ ] Import the selected baseline without overwriting or silently dropping existing work

## Stage 2 — Build and quality pipeline
- [ ] Add CI that builds the actual solution and runs its real tests
- [ ] Add static analysis and dependency/security checks where practical
- [ ] Produce versioned build artifacts and retain logs
- [ ] Verify clean install, launch, upgrade, repair, and uninstall on Windows

## Stage 3 — Core reliability
- [ ] Stabilize startup, window resize/minimize/close, settings, logging, and diagnostics
- [ ] Validate chat/model configuration and online/offline behavior
- [ ] Validate voice device discovery, cancellation, language selection, and graceful fallback
- [ ] Validate persistence, encryption, backup, and recovery

## Stage 4 — Voice-first assistant and action capabilities
- [ ] Implement reliable voice-first interaction and explicit spoken-command routing
- [ ] Implement orchestrator and specialist-agent contracts
- [ ] Add approval-gated computer, browser, and file actions
- [ ] Add integrations incrementally with permission, cancellation, and failure tests

## Stage 5 — UX and compatibility
- [ ] Refine dashboard, settings, layout, and accessibility
- [ ] Test on the stated low-resource Windows 11 PC and representative ordinary PCs
- [ ] Publish only verified installers with release notes and checksums

## Release gate
A release is not ready until source builds, automated tests pass, critical workflows are manually verified, the installer is tested on a clean Windows environment, and known limitations are disclosed.
