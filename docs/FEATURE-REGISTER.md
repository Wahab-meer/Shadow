# SHADOW Feature Register

**Status legend:** Planned = requested but not implemented/verified; In progress = active work with code evidence; Implemented = code exists; Tested = verification evidence recorded; Blocked = dependency prevents progress.

**Current baseline:** The new .NET 8 WPF solution and initial navigation shell exist on the work/shadow-v1-foundation branch. Only the desktop shell/navigation is in progress. No AI capability is yet claimed complete or tested.

## Desktop shell and experience
- [x] .NET 8 WPF solution and Windows app entry point (implemented; CI build pending)
- [~] Unified dark command-center shell and section navigation (initial implementation; visual/runtime verification pending)
- [ ] Responsive layout, motion, accessibility and polished settings
- [ ] Diagnostics and actionable error reporting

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

## Compatibility and delivery
- [ ] Hardware capability detection without unnecessary GPU dependency
- [ ] Windows compatibility matrix (x64 first; other architectures only when supported)
- [ ] Automated tests and clean Windows build verification
- [ ] Installer, upgrade, repair, and uninstall verification

## Evidence required to change status
Every checked item must link to implementation location and a test record. End-to-end capabilities need workflow tests. A placeholder, interface control, mock, or compile success alone is insufficient.
