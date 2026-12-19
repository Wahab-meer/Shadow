# SHADOW

SHADOW is a Windows desktop personal AI assistant being rebuilt as a unified, agent-oriented application.

## Implemented foundation

- .NET 8 WPF Windows desktop solution (SHADOW.sln)
- Dark purple/blue command-center shell with Overview, AI Chat, Agents, Voice Studio, Memory, Computer Control, Files & Projects, and Settings navigation
- Separate SHADOW.Core library with provider-neutral chat, agent and voice contracts
- Initial OpenAI-compatible voice adapter for audio transcription and WAV speech synthesis, plus a core speech→chat→speech orchestration service (microphone capture and playback integration are not yet implemented)
- AI Chat streams responses through an agent registry and orchestrator to the Conversation Agent; specialist-agent routing is still in development
- Provider settings for API base URL, model and key, with a short-request connection test
- API key and local conversation history protected with Windows DPAPI for the current Windows user
- Conversation history restores across launches, retains up to 200 messages and can be cleared with confirmation
- Standard-user launch manifest; the shell does not request administrator privileges
- No mandatory discrete GPU dependency

## Provider setup

Open **Settings**, enter an OpenAI-compatible API base URL, model name and API key, then save. The default endpoint field is https://api.openai.com/v1; use a model name enabled for your provider account. The key is encrypted on the current Windows account and is not written into the repository.

In **Settings**, use **Test connection** to send one short prompt and confirm that the configured endpoint and model return a response. This may incur a small provider charge.

Open **AI Chat** and send a message. Responses stream into the conversation as they are generated; use **Stop** to cancel an in-flight response. Completed exchanges are stored locally in encrypted form. Use **Clear history** to remove the saved conversation history; SHADOW asks for confirmation first.

## Product architecture

The intended design is a central orchestrator coordinating specialist capabilities: conversation, voice, memory, coding, browser automation and desktop automation. The current orchestrator spine routes the chat experience through a registered Conversation Agent; other specialist agents and intent-based skill routing are planned.

Actions that can affect the user's computer or external accounts must use scoped permissions, previews and user confirmation. SHADOW must not claim an action succeeded unless the underlying operation reports success.

## Compatibility direction

The first target is Windows 11 x64, including modest PCs (the initial target profile is 4 GB RAM and entry-level graphics). The desktop shell must not require a GPU. Heavy models and optional services must be configurable and must not block basic app startup. Actual compatibility claims require testing on real hardware.

## Build and run

On Windows with the .NET 8 SDK:

```powershell
dotnet restore SHADOW.sln
dotnet build SHADOW.sln --configuration Release
dotnet test SHADOW.sln --configuration Release
dotnet run --project src/SHADOW/SHADOW.csproj
```

Windows CI run #226 completed successfully: the .NET 8 Release solution build and all 23 automated tests passed (19 core/voice and 4 encrypted-storage tests). The Windows audio-device adapter now contains explicit microphone capture and WAV playback primitives, but it is not yet wired into the Voice Studio UI or verified end-to-end. The WPF interface, physical microphone/speaker devices and live provider still need manual testing on a real Windows PC with a provider account.

## Honest implementation status

This is an early working foundation, **not a feature-complete assistant**. Intent-based routing to specialist agents, user-controlled semantic memory, end-to-end Urdu/English voice interaction, wake word, browser automation, permissioned desktop control, coding workflows, hardware compatibility testing and signed installer packaging remain pending.

No capability should be described as complete until its implementation and tests are recorded. See:

- [Feature register](docs/FEATURE-REGISTER.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Source recovery audit](docs/SOURCE-RECOVERY.md)
- [Security policy](SECURITY.md)
