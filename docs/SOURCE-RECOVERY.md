# SHADOW Source Policy

**Current decision:** Build the application cleanly in this canonical repository. The user confirmed on 2026-12-14 that there is no ZIP or old source to import and requested a fresh project.

## Rules

- Do not import historical ZIPs or snapshots as the current application.
- Do not reuse the old SHADOWS repository or assume its branches/builds are authoritative.
- Keep the current source history recoverable through focused commits.
- Preserve the feature register and mark capabilities complete only with implementation and test evidence.
- Any later source archive explicitly supplied by the user must be reviewed separately before use.

## Current canonical source

- Repository: https://github.com/Wahab-meer/Shadow
- Default branch: main
- Development branch: work/core-desktop-foundation
- Application: .NET 8 WPF, Windows desktop
