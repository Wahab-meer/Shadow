# SHADOW

SHADOW is a Windows desktop personal AI assistant being rebuilt as a unified, agent-oriented application.

## Current application foundation

- .NET 8 WPF Windows desktop solution (SHADOW.sln)
- Dark purple/blue command-center shell with navigation for Overview, AI Chat, Agents, Voice Studio, Memory, Computer Control, Files & Projects, and Settings
- Basic navigation behavior and clear in-progress status messaging
- Standard-user launch manifest; the shell does not request administrator privileges
- No mandatory discrete GPU dependency

## Product architecture

The intended design is a central orchestrator coordinating specialist capabilities: conversation, voice, memory, coding, browser automation and desktop automation. Each capability will be implemented behind a clear service boundary and tracked in the feature register.

Actions that can affect the user's computer or external accounts must use scoped permissions, previews and user confirmation. SHADOW must not claim an action succeeded unless the underlying operation reports success.

## Compatibility direction

The first target is Windows 11 x64, including modest PCs (the initial target profile is 4 GB RAM and entry-level graphics). The desktop shell must not require a GPU. Heavy local models and optional services must be configurable and must not block basic app startup. Actual compatibility claims require testing on real hardware.

## Build and run

On Windows with the .NET 8 SDK:

```powershell
dotnet restore SHADOW.sln
dotnet build SHADOW.sln --configuration Release
dotnet run --project src/SHADOW/SHADOW.csproj
```

GitHub Actions runs the Windows .NET build for solution changes. A successful connector commit is not itself proof that the app builds; use the CI run result as the build gate.

## Honest implementation status

This branch is the initial application shell, **not a feature-complete assistant**. The following are still pending implementation and verification: model/provider connectivity, real chat requests, persistent encrypted memory, Urdu/English speech recognition and synthesis, wake word, orchestrator and specialist agents, browser automation, permissioned desktop control, coding workflows, automated tests, hardware compatibility checks, and signed installer packaging.

No capability should be described as complete until its implementation and tests are recorded. See:

- [Feature register](docs/FEATURE-REGISTER.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Source recovery audit](docs/SOURCE-RECOVERY.md)
- [Security policy](SECURITY.md)
