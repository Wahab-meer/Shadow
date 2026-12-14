# SHADOW Delivery Roadmap

A stage advances only with recorded evidence.

## Stage 0 — Repository foundation
- [x] Confirm public visibility and proprietary licensing decision
- [x] Establish repository policy, security guidance, and feature register
- [ ] Verify GitHub repository settings and protections
- [ ] Confirm branch/PR workflow

## Stage 1 — Source recovery and audit
- [ ] Locate authoritative existing SHADOW source and exact commit (blocked: previous repo currently returns 404; see SOURCE-RECOVERY.md)
- [ ] Create and verify a recoverable backup before migration
- [ ] Inventory projects, dependencies, features, settings, tests, and installer
- [ ] Record baseline build/test results and known defects
- [ ] Import source without overwriting or silently dropping existing work

## Stage 2 — Build and quality pipeline
- [ ] Add CI that builds the actual solution and runs its real tests
- [ ] Add static analysis and dependency/security checks where practical
- [ ] Produce versioned build artifacts and retain logs
- [ ] Verify clean install, launch, upgrade, repair, and uninstall on Windows

## Stage 3 — Core reliability
- [ ] Stabilize startup, settings, logging, error recovery, and diagnostics
- [ ] Validate chat/model configuration and online/offline behavior
- [ ] Validate voice device discovery and graceful fallback
- [ ] Validate persistence, encryption, backup, and recovery

## Stage 4 — Agent and action capabilities
- [ ] Implement orchestrator and specialist-agent contracts
- [ ] Add approval-gated computer, browser, and file actions
- [ ] Add integrations incrementally with permission and failure tests

## Stage 5 — UX and compatibility
- [ ] Refine dashboard, settings, layout, and accessibility
- [ ] Test on low-resource hardware and representative ordinary PCs
- [ ] Publish only verified installers with release notes and checksums

## Release gate
A release is not ready until source builds, automated tests pass, critical workflows are manually verified, the installer is tested on a clean Windows environment, and known limitations are disclosed.
