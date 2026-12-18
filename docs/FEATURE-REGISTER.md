# SHADOW Feature Register

**Status legend:** Planned = requested but not implemented/verified here; In progress = active work with evidence; Implemented = code exists in the selected repository baseline; Tested = verification evidence recorded; Blocked = dependency prevents progress.

**Baseline:** This repository contains planning records only; no desktop application source has been imported. Historical WPF/.NET 8 prototype archives have now been recovered and inspected in the user's Library. Their source-level features are recorded below as archive evidence only, not as implemented or tested features of this repository. See [SOURCE-RECOVERY.md](SOURCE-RECOVERY.md).

## Archive evidence — not yet migrated or verified

| Capability | Evidence in Dec 8 unified snapshot | Current verification |
|---|---|---|
| Online AI chat | OpenAI-compatible Chat Completions request code | Not built or network-tested |
| Conversation history | SQLite message table and history loading | Not migration-tested |
| User-triggered memory | SQLite memory records and recent-memory context | Not privacy/security-tested |
| Speech output | Windows SAPI synthesizer, voice selection, speed, stop | Not tested on target PC |
| Speech input | Windows Speech Recognition dictation and confidence filter | Urdu language availability not verified |
| Computer actions | Permission-prompted Notepad and Calculator launch | Limited prototype only |
| Dashboard | WPF navigation and dark UI | Not usability or resize-tested |

The archived README states that no dedicated Urdu voice model, guaranteed Urdu recognizer, offline LLM, wake word, advanced computer control, full file operations, auto-updater, or signed installer is included. These archive observations do not change the status of any feature below.

## Core assistant
- [ ] AI chat, streaming responses, cancellation, conversation history
- [ ] Universal Agent / main orchestrator
- [ ] Specialist agents and skill routing
- [ ] Online model configuration and provider abstraction
- [ ] Offline/local model integration and resource-aware fallback
- [ ] Character/personality configuration and persistence

## Voice and language
- [ ] Speech input and speech output
- [ ] Pakistani Urdu script, Roman Urdu, English, and mixed-language commands
- [ ] Natural Urdu speech recognition and text-to-speech
- [ ] Wake word and hands-free conversation
- [ ] Microphone discovery, device switching, disconnect recovery, and graceful no-microphone mode

## Memory and data
- [ ] Persistent user-controlled memory
- [ ] Encrypted local database and sensitive-data handling
- [ ] Backup, export, restore, and recovery flow
- [ ] Clear data boundaries and privacy controls

## Computer and browser control
- [ ] Approval-gated keyboard and mouse actions
- [ ] Application launch and window management
- [ ] File operations with confirmation for destructive actions
- [ ] Browser automation for supported browsers and HTTP/HTTPS workflows
- [ ] Software installation with explicit approval and trusted-source checks
- [ ] Safe execution, audit log, cancellation, and recovery

## Development and creative tools
- [ ] Coding agent for projects, IDEs, builds, tests, and fixes
- [ ] Video editing and content-production workflows
- [ ] Image, logo, thumbnail, and graphic-design workflows
- [ ] YouTube workflow automation
- [ ] Facebook and Instagram management integrations

## Devices and connectivity
- [ ] Phone integration
- [ ] Secure connection to additional PCs
- [ ] Permission model for remote actions and device pairing

## Desktop experience and compatibility
- [ ] Unified dashboard and navigation
- [ ] Clean responsive layout, animation, and accessibility
- [ ] Settings, diagnostics, and actionable error reporting
- [ ] Hardware capability detection without unnecessary GPU dependency
- [ ] Windows compatibility matrix (x64 first; other architectures only when supported)
- [ ] Installer, upgrade, repair, and uninstall verification

## Evidence required to change status

Every checked item must link to implementation location and a test record in the selected repository baseline. End-to-end capabilities need workflow tests. A historical archive, placeholder, interface control, mock, or compile success alone is insufficient.
