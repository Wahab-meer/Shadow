# SHADOW Feature Register

**Status legend:** Planned = not implemented; In progress = code exists but end-to-end verification remains; Implemented = complete implementation with appropriate verification; Tested = verification evidence recorded; Blocked = dependency prevents progress.

**Current baseline:** The new .NET 8 WPF app builds on Windows CI with zero warnings. The latest Windows CI run (#96) completed successfully with a zero-warning Release build and 9 passing core tests, including streaming and cancellation coverage. Manual launch and live provider verification on a user's Windows PC remain pending.

## Desktop shell and experience
- [x] .NET 8 WPF solution and Windows app entry point (Windows CI Release build passed)
- [~] Unified dark command-center shell and section navigation (build passed; visual/runtime verification pending)
- [ ] Responsive layout, motion, accessibility and polished settings
- [~] Provider connection test using a short model request (code and CI build verified; live provider/UI test pending)\n- [ ] Broader diagnostics and actionable error reporting

## Core assistant
- [~] OpenAI-compatible provider abstraction and chat-completions request/response client (core tests pass; live provider verification pending)
- [~] AI Chat page with in-session conversation context (build passed; manual UI and live API verification pending)
- [~] Streaming responses and cancellation (client and UI implemented; 9 core tests pass in Windows CI; manual UI/provider verification pending)
- [ ] Persistent conversation history
- [ ] Universal Agent / main orchestrator
- [ ] Specialist agents and skill routing
- [x] Provider URL/model/API key settings; API key encrypted with Windows DPAPI for current user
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
- [ ] Encrypted local database and sensitive-data handling beyond provider credentials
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
- [~] Windows CI Release build and 9 core tests (run #88 passed; manual Windows app verification remains pending)
- [ ] Manual Windows startup, chat, settings and device verification
- [ ] Installer, upgrade, repair, and uninstall verification

## Evidence required to change status
Every checked item must link to implementation location and a test record. End-to-end capabilities need workflow tests. A placeholder, interface control, mock, or compile success alone is insufficient.
