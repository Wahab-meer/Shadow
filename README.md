# SHADOW

SHADOW is a Windows desktop AI assistant project. The repository is currently being prepared for a verified source-code import and staged implementation.

## Repository policy

- **Visibility:** Public
- **License:** Proprietary. The proprietary notice does not make a public repository private; GitHub's Terms still allow users to view and fork public repositories. See [GitHub's licensing guidance](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/licensing-a-repository).
- **Default branch:** `main` is reserved for reviewed, stable changes.
- **Development:** Work is carried out on focused branches and merged only after review and verification.

See [LICENSE](LICENSE), [SECURITY.md](SECURITY.md), and the project records in [docs/](docs/).

## Current state

This repository currently contains the initial README baseline only. The application source, solution files, build pipeline, and installer have **not yet been imported or verified here**. No feature should be considered implemented merely because it appears in the roadmap.

## Project records

- [Feature register](docs/FEATURE-REGISTER.md) — requested capabilities and honest status tracking.
- [Architecture direction](docs/ARCHITECTURE.md) — intended modular architecture; subject to source audit.
- [Roadmap](docs/ROADMAP.md) — staged delivery and verification gates.
- [Source recovery audit](docs/SOURCE-RECOVERY.md) — provenance and safe migration gate.
- [Contributing](CONTRIBUTING.md) — branch, commit, and review rules.

## Development principles

1. Audit and preserve existing project source before migration.
2. Keep a recoverable Git history; never replace the project with an unrelated rewrite.
3. Track each capability as planned, in progress, implemented, tested, or blocked.
4. Do not call a build, test, installer, or hardware check successful unless its result is recorded.
5. Keep credentials, tokens, and personal information out of Git.

## Intended platform

Windows desktop, with x64 as the initial packaging target and compatibility work for ordinary Windows PCs. Minimum hardware support must be established by real tests rather than promises. Until the application source is imported, CI can validate repository records but cannot perform an application build.
