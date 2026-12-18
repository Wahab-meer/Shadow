# SHADOW Source Recovery and Audit

**Status:** Historical development source archives recovered and inspected. The exact source revision that produced the December 10 installed executable is still not identified. No application source has been imported into this repository.

## Repository audit

- Target repository: `Wahab-meer/Shadow`, public, default branch `main`.
- The earlier repository `Wahab-meer/SHADOWS` could not be verified; GitHub returned 404 during the prior audit.
- The current repository contains governance and planning records, not a runnable desktop application.
- Historical archives remain in the user's ChatGPT Library. They were materialized for read-only inspection; the Library originals were not modified.

## Recovered archive inventory

The following archives were found in the Library, dated December 7–8, 2026:

| Archive | Created (UTC) | Size |
|---|---:|---:|
| `SHADOW-Foundation-Preview.zip` | Dec 7 16:24 | 5,392 bytes |
| `SHADOW-Foundation-Stage.zip` | Dec 8 16:32 | 5,675 bytes |
| `SHADOW-Online-AI-Stage.zip` | Dec 8 20:04 | 9,499 bytes |
| `SHADOW-Voice-Output-Stage.zip` | Dec 8 20:05 | 9,126 bytes |
| `SHADOW-Voice-Input-Stage.zip` | Dec 8 20:06 | 10,754 bytes |
| `SHADOW-Voice-Preferences-Stage.zip` | Dec 8 20:11 | 12,696 bytes |
| `SHADOW-Voice-Stop-Control-Stage.zip` | Dec 8 20:13 | 12,361 bytes |
| `SHADOW-Unified-Development-Build.zip` | Dec 8 20:30 | 12,687 bytes |

The unified archive's SHA-256 was independently computed from the materialized bytes:

`62f1e05e2ad3091d8f6f6b56225175f703683d2d965031d259b09440b92d1acc`

The unified archive includes:
- `SHADOW.sln`
- `src/SHADOW/SHADOW.csproj`
- `src/SHADOW/App.xaml` and code-behind
- `src/SHADOW/MainWindow.xaml`
- `src/SHADOW/MainWindow.xaml.cs`
- `Build-And-Run-SHADOW.ps1`
- `README-UR.md`

The project targets `net8.0-windows`, uses WPF, and references `Microsoft.Data.Sqlite 8.0.11` and `System.Speech 8.0.0`. The unified C# window code is approximately 22.5 KB.

## Capabilities visible in the unified snapshot

The source and its Urdu README indicate an early, limited prototype containing:
- OpenAI-compatible Chat Completions requests using a user-configured endpoint, model, and session-only API key.
- SQLite conversation history and user-triggered memory records; recent memories are inserted into AI context.
- Windows SAPI speech output, installed-voice selection, speed setting, and stop/cancel speech.
- Windows Speech Recognition dictation, with recognized text presented for review rather than automatically sent.
- A small set of permission-prompted local commands (Notepad and Calculator).
- A dark WPF dashboard with Dashboard, Chat, Voice, Voice Settings, Computer Control, Files, Memory, and Settings navigation labels.

These are source-level observations, not verified end-to-end features. The archive README itself says compilation was not performed in its original environment and that Windows microphone/voice testing is required.

## Known limitations in this snapshot

- No test project, installer project, specialist-agent framework, or verified offline LLM path is present in the unified archive.
- Urdu speech recognition depends on a suitable Windows recognizer being installed; the code may fall back to another installed language. Pakistani Urdu STT is not verified.
- Urdu-quality TTS depends on an installed Windows voice; the archive does not bundle a dedicated Urdu voice model.
- Computer actions are limited to explicit Notepad and Calculator launch flows. This is not full computer control or browser automation.
- The API key is held in memory for the session and must be entered again after restart; this is not a persistent encrypted credential vault.
- The archive README explicitly lists wake word, offline LLM, advanced computer control, full file operations, auto-updater, and signed installer as absent.

## Installed-build crash comparison

The user's December 10 diagnostic log records a WPF startup `XamlParseException`: a case-sensitive static resource named `NavButton` could not be found. The recovered December 8 unified archive's `MainWindow.xaml` does not reference `NavButton`. Therefore, this archive is not proven to be the exact source revision that produced the installed executable. The mismatch remains unresolved; it is not evidence that the historical archive is the final or correct build.

## Build verification in this audit

The archive files were opened and their contents inspected. A local compile was not possible in this working environment because the .NET SDK is not installed. No Windows build, automated test, microphone test, installer test, or low-resource PC test is claimed as passing.

## Safe next steps

1. Preserve the recovered Library archives as immutable historical backups.
2. Recover the source revision or CI artifact corresponding to the December 10 installed executable, if available.
3. Compare all recovered stage snapshots and any later build artifacts before selecting a baseline.
4. Set up a Windows/.NET 8 build environment and compile each candidate baseline without overwriting the original archives.
5. Fix and test the startup resource failure against the exact source that produced it.
6. Import only the selected, reviewed baseline on a separate development branch; keep the new repository history recoverable.
7. Add real automated tests and CI build evidence before calling the application runnable.

## Current decision

Historical source recovery is no longer wholly blocked: multiple real WPF/.NET source archives are available and inspected. Selection of the authoritative installed-build source, Windows build verification, and safe migration remain blocked. Do not claim a complete assistant or installer until the release gates pass.
