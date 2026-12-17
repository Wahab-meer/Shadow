# SHADOW

SHADOW is a voice-first Windows desktop AI assistant, built from a clean application foundation.

## Current implementation status

The repository now contains the first WPF desktop application shell targeting .NET 8 on Windows. It includes a resizable desktop window, a dark purple/blue visual foundation, working workspace navigation, and explicit status labels for capabilities that are not connected yet.

**Not implemented yet:** AI chat, speech recognition, speech synthesis, wake word, persistent memory, browser automation, computer control, offline models, and installer packaging. The UI does not pretend these capabilities are operational.

## Build

Requirements: Windows 10/11 x64 and .NET 8 SDK.

~~~powershell
dotnet build SHADOW.sln --configuration Release
dotnet run --project src/SHADOW/SHADOW.csproj
~~~

## Direction

The interaction model takes inspiration from Stonic AI's voice-led character experience: a visible assistant identity, a clear conversation surface, and accessible memory/character/skills/settings areas. SHADOW is an independent implementation; it does not copy Stonic's proprietary code or assets. SHADOW's goal extends beyond a companion experience into approval-gated computer and development workflows.

See [docs/FEATURE-REGISTER.md](docs/FEATURE-REGISTER.md) for the capability checklist and [docs/ROADMAP.md](docs/ROADMAP.md) for staged delivery.

## Repository policy

- Public repository
- Proprietary project license
- main reserved for reviewed, stable changes
- Focused work branches for implementation
