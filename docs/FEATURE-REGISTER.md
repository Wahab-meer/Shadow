# SHADOW Feature Register

**Status legend:** Planned = requested but not implemented; In progress = active work with evidence; Implemented = code exists; Tested = verification evidence recorded; Blocked = dependency prevents progress.

**Current baseline:** A .NET 8 WPF desktop shell exists on branch `work/core-desktop-foundation`. A focused conversation message domain model and MSTest project are now being added on `work/voice-core-tests`; CI verification is running. The shell is not yet a working AI or voice assistant. No manual Windows launch smoke-test evidence exists yet.

## Core assistant
- [ ] AI chat, streaming responses, cancellation, conversation history
- [x] Conversation message domain model with role/content validation (implemented; automated tests pending CI result)
- [ ] Universal Agent / main orchestrator
- [ ] Specialist agents and skill routing
- [x] Provider-neutral streaming chat contract and OpenAI-compatible SSE client (implemented; integration tests pending)
- [ ] Secure online/local model configuration UI and secret storage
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
- [x] Initial WPF desktop shell and workspace navigation (Implemented)
- [ ] Manual Windows launch, resize/minimize/close smoke test
- [ ] Automated application tests (initial conversation-model unit tests added; broader UI/service coverage still required)
- [ ] Fully responsive layout, animation, and accessibility verification
- [ ] Settings, diagnostics, and actionable error reporting
- [ ] Hardware capability detection without unnecessary GPU dependency
- [ ] Windows compatibility matrix (x64 first; other architectures only when supported)
- [ ] Installer, upgrade, repair, and uninstall verification

## Evidence required to change status
Every implemented item must link to its implementation location. Every Tested item must also link to a test record. End-to-end capabilities need workflow tests. A placeholder, interface control, mock, or compile success alone is insufficient.
