# SHADOW Source Recovery and Audit

**Status:** Blocked pending recovery of the authoritative application source. No application code has been imported into this repository.

## Repository audit

- The target repository `Wahab-meer/Shadow` is public and its default branch is `main`.
- At the initial audit, `main` contained only a placeholder README and one initial commit.
- The previously referenced repository `Wahab-meer/SHADOWS` returned GitHub 404 during this audit. Its contents and previously mentioned branch/commit could not be verified.
- The target repository's source must not be replaced with an unverified snapshot.

## Available historical source snapshot

The Library contains `SHADOW-Unified-Development-Build.zip`, dated 2026-12-08. Its SHA-256 is:

`62f1e05e2ad3091d8f6f6b56225175f703683d2d965031d259b09440b92d1acc`

The archive contains a single WPF application project:
- `SHADOW.sln`
- `src/SHADOW/SHADOW.csproj`
- `src/SHADOW/App.xaml` and code-behind
- `src/SHADOW/MainWindow.xaml`
- `src/SHADOW/MainWindow.xaml.cs` (355 lines)
- `Build-And-Run-SHADOW.ps1`

The project targets `net8.0-windows`, uses WPF, and references `Microsoft.Data.Sqlite 8.0.11` and `System.Speech 8.0.0`. The archive has no test project, installer project, or specialist-agent architecture. Other available Foundation, Online AI, and Voice stage archives are also dated December 7–8 and are historical incremental snapshots.

## Why this snapshot is not being imported as the current application

The installed application diagnostics supplied on 2026-12-10 report a WPF startup failure: `XamlParseException` caused by a missing case-sensitive static resource named `NavButton`. The December 8 snapshot's `MainWindow.xaml` does not reference `NavButton`; therefore, it is not the same source revision as the installed application that failed to launch.

Importing this older snapshot as the current source would risk replacing later work and losing features. It is retained as historical evidence only.

## Required recovery steps

1. Recover the exact source branch/commit that produced the installed build, or obtain a complete source archive from that build.
2. Verify the source against its commit, build workflow, and installer timestamp/version.
3. Create a separate archival backup before any migration.
4. Inventory all projects, dependencies, resources, tests, and installer scripts.
5. Compare the recovered source with the historical December 8 snapshots and the crash diagnostics.
6. Only then import the verified source into this repository and update the feature register.

## Current decision

Do not treat the December 8 prototype as the authoritative SHADOW application. Do not delete or overwrite existing source. The application build and installer pipeline remain unverified until the authoritative source is recovered.
