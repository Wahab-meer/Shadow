# SHADOW Feature Register

**Status legend:** Planned = not implemented; In progress = code exists but end-to-end verification remains; Implemented = complete implementation with appropriate verification; Tested = verification evidence recorded; Blocked = dependency prevents progress.

**Latest verified baseline:** Windows CI run #226 completed successfully: .NET 8 Release build and all 23 automated tests passed (19 core/voice tests and 4 encrypted-storage tests). Manual launch, live provider verification, and physical audio-device testing on a user's Windows PC remain pending.

## Desktop shell and experience
- [x] .NET 8 WPF solution and Windows app entry point (Windows CI Release build passed)
- [~] Unified dark command-center shell and section navigation (build passed; visual/runtime verification pending)
- [ ] Responsive layout, motion, accessibility and polished settings
- [~] Provider connection test using a short model request (code and CI build verified; live provider/UI test pending)
- [ ] Broader diagnostics and actionable error reporting

## Core assistant
- [~] OpenAI-compatible provider abstraction and chat-completions client (core tests pass; live provider verification pending)
- [~] AI Chat page with in-session conversation context (build passed; manual UI and live API verification pending)
- [~] Streaming responses and cancellation (client and UI implemented; 9 transport/provider tests pass; manual UI/provider verification pending)
- [~] Agent registry and orchestrator contracts; chat is routed through the registered Conversation Agent (4 routing tests pass; intent-based specialist selection remains pending)
- [ ] Universal Agent intent understanding and skill routing across specialist agents
- [ ] Specialist agents for coding, research, files, browser, voice and creative work
- [x] Provider URL/model/API key settings; API key encrypted with Windows DPAPI for current user
- [ ] Offline/local model integration and resource-aware fallback
- [ ] Character/personality configuration and persistence

## Voice and language
- [~] Provider-neutral voice contracts, OpenAI-compatible transcription/speech HTTP adapter, and speech→chat→speech orchestration service (implementation and automated tests included in successful CI run #226)
- [~] Windows microphone capture and WAV playback adapter with device enumeration, explicit recording start/stop, and cancellation-aware playback (code and build verified; not yet wired into Voice Studio or tested with physical devices)
- [ ] Voice Studio UI integration, recording lifecycle controls, interruption and audio-device recovery
- [ ] Speech input and speech output
- [ ] Pakistani Urdu script, Roman Urdu, English, and mixed-language commands
- [ ] Pakistani Urdu recognition quality and natural Urdu text-to-speech verification
- [ ] Wake word and hands-free conversation
- [ ] Microphone discovery, device switching, disconnect recovery, and graceful no-microphone mode

## Memory and data
- [~] Encrypted local conversation history (DPAPI, up to 200 messages, restore on startup and confirmed clear action; 4 storage tests pass; manual UI verification pending)
- [ ] Persistent user-controlled semantic memory
- [ ] Encrypted local database beyond the current DPAPI-protected files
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
- [x] Windows CI Release build and 23 automated tests (run #226 passed; zero-warning status not yet independently confirmed)
- [ ] Manual Windows startup, chat, settings and device verification
- [ ] Installer, upgrade, repair, and uninstall verification

## Evidence required to change status
Every checked item must link to implementation location and a test record. End-to-end capabilities need workflow tests. A placeholder, interface control, mock, or compile success alone is insufficient.
