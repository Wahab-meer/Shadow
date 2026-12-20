# SHADOW Feature Register

**Product reference:** Stonic AI's currently published Windows desktop companion experience. This register describes requirements to implement independently; it does not imply existing code or feature completion.

**Legacy exclusion:** No previous SHADOW code, UI, features, assets, or architecture may be used. All implementation must be new.

**Status legend:** Planned, In progress, Implemented, Tested, Blocked. Nothing is marked implemented or tested until evidence exists in this repository.

## Desktop companion experience
- [ ] Persistent desktop companion presence
- [In progress] Initial responsive WPF desktop shell (foundation only; pending Windows CI verification)
- [ ] Original polished animated interface and character presentation
- [ ] Character selection/custom identity, name, voice, and personality
- [ ] Optional floating/always-visible desktop mode
- [ ] Responsive layout and normal Windows window controls

## Conversation
- [ ] Natural real-time voice conversation
- [ ] Text chat
- [ ] Streaming responses and interruption
- [ ] Global push-to-talk hotkey configurable by user
- [ ] Optional hands-free conversation
- [ ] Spoken-first greetings or contextual responses, controlled by settings

## Memory
- [ ] Local persistent memory
- [ ] Memory visible to user, editable, pinnable, and deletable
- [ ] Contextual recall and follow-up understanding
- [ ] Pause/resume memory and clear-memory controls
- [ ] Local backup and restore

## Skills and PC assistance
- [ ] Enable/disable skills
- [ ] Open applications by voice
- [ ] Find and open files with permission
- [ ] Open websites and perform browser lookups
- [ ] Media playback/control where supported
- [ ] Basic PC status and resource explanations
- [ ] Task progress display, stop action, and Esc cancellation
- [ ] Approval prompts for sensitive or consequential actions

## Awareness and privacy
- [ ] Optional screen/context awareness
- [ ] Awareness can be disabled immediately and visibly
- [ ] No camera or screen capture without explicit user-facing controls
- [ ] Clear explanation of what is sent to cloud AI
- [ ] Local storage for memory and local PC operations
- [ ] Secure handling of credentials and sensitive data

## Language and accessibility
- [ ] Urdu script, Roman Urdu, English, and mixed-language conversation
- [ ] Speech recognition language/device selection
- [ ] Speech output voice selection and rate
- [ ] Keyboard navigation, readable scaling, and accessible controls
- [ ] Graceful operation when no microphone is available

## Installation and performance
- [ ] Windows 10/11 x64 installer
- [ ] No dedicated GPU requirement for core cloud-assisted use
- [ ] Resource-aware startup and idle behavior
- [ ] Test 4GB RAM and 8GB+ RAM systems
- [ ] Network and microphone diagnostics
- [ ] Update, repair, rollback, and clean uninstall

## Verification rule

Every item must link to new implementation code and a reproducible test. A mock screen, marketing description, or successful compile alone does not establish a working feature.
