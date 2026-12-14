# SHADOW

SHADOW is a Windows desktop personal AI assistant being rebuilt as a unified, agent-oriented application.

## Implemented foundation

- .NET 8 WPF Windows desktop solution (SHADOW.sln)
- Dark purple/blue command-center shell with Overview, AI Chat, Agents, Voice Studio, Memory, Computer Control, Files & Projects, and Settings navigation
- Separate SHADOW.Core library with an OpenAI-compatible chat client abstraction
- Streaming AI Chat UI with in-session conversation context and a Stop control
- Provider settings for API base URL, model and key, with a short-request connection test
- API key protected locally with Windows DPAPI for the current Windows user
- Standard-user launch manifest; the shell does not request administrator privileges
- No mandatory discrete GPU dependency
- Windows CI Release build and nine passing core tests

## Provider setup

Open **Settings**, enter an OpenAI-compatible API base URL, model name and API key, then save. The default endpoint field is https://api.openai.com/v1; use a model name enabled for your provider account. The key is encrypted on the current Windows account and is not written into the repository.

In **Settings**, use **Test connection** to send one short prompt and confirm that the configured endpoint and model return a response. This may incur a small provider charge. Save settings when ready.\n\nOpen **AI Chat** and send a message. Responses stream into the conversation as they are generated; use **Stop** to cancel an in-flight response. Conversation history currently lasts only for the open app session. Persistent history and live-provider end-to-end verification remain future work.

## Product architecture

The intended design is a central orchestrator coordinating specialist capabilities: conversation, voice, memory, coding, browser automation and desktop automation. Each capability will be implemented behind a clear service boundary and tracked in the feature register.

Actions that can affect the user's computer or external accounts must use scoped permissions, previews and user confirmation. SHADOW must not claim an action succeeded unless the underlying operation reports success.

## Compatibility direction

The first target is Windows 11 x64, including modest PCs (the initial target profile is 4 GB RAM and entry-level graphics). The desktop shell must not require a GPU. Heavy models and optional services must be configurable and must not block basic app startup. Actual compatibility claims require testing on real hardware.

## Build and run

On Windows with the .NET 8 SDK:

```powershell
dotnet restore SHADOW.sln
dotnet build SHADOW.sln --configuration Release
dotnet test tests/SHADOW.Core.Tests/SHADOW.Core.Tests.csproj --configuration Release
dotnet run --project src/SHADOW/SHADOW.csproj
```

GitHub Actions runs the Windows Release build and core tests. The latest verified Windows CI run (#96) built with 0 compiler warnings and passed all 9 core tests. Coverage includes provider endpoint validation, streamed response parsing, request options and cancellation.

## Honest implementation status

This is an early working foundation, **not a feature-complete assistant**. Live provider use still needs manual verification with a real account key. Persistent memory, Urdu/English speech recognition and synthesis, wake word, orchestrator and specialist agents, browser automation, permissioned desktop control, coding workflows, hardware compatibility testing and signed installer packaging remain pending.

No capability should be described as complete until its implementation and tests are recorded. See:

- [Feature register](docs/FEATURE-REGISTER.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Source recovery audit](docs/SOURCE-RECOVERY.md)
- [Security policy](SECURITY.md)
