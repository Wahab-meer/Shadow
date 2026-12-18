# SHADOW

SHADOW is a voice-first Windows desktop AI assistant project. The repository is being prepared for a verified application-source recovery and staged implementation.

## Repository policy

- **Visibility:** Public
- **License:** Proprietary. Public visibility still permits viewing and forking through GitHub's platform functionality; it does not grant a general software license.
- **Default branch:** `main` is reserved for reviewed, stable changes.
- **Development:** Work should use focused branches and be merged only after review and verification.

See [LICENSE](LICENSE), [SECURITY.md](SECURITY.md), and the project records in [docs/](docs/).

## Current verified state

The repository contains project governance and planning records, including a feature register, architecture direction, roadmap, source-recovery audit, and a starter GitHub Actions workflow.

**The SHADOW desktop application source has not yet been imported into this repository.** There is currently no solution or application project here, so no application build, feature, or Windows installer can be claimed as passing from this repository. The CI workflow can check repository records; its .NET build step is intentionally skipped until a solution is present.

The source-recovery audit records a historical December 8 WPF snapshot and December 10 installed-app crash diagnostics. The historical snapshot does not match the installed build's reported missing `NavButton` resource, so it must not be treated as the authoritative source or imported as a replacement. See [docs/SOURCE-RECOVERY.md](docs/SOURCE-RECOVERY.md).

## Project records

- [Feature register](docs/FEATURE-REGISTER.md) — requested capabilities and evidence-based status tracking.
- [Architecture direction](docs/ARCHITECTURE.md) — intended modular architecture, subject to source audit.
- [Roadmap](docs/ROADMAP.md) — staged delivery and verification gates.
- [Source recovery audit](docs/SOURCE-RECOVERY.md) — source provenance and safe migration gate.
- [Contributing](CONTRIBUTING.md) — branch, commit, and review rules.

## Development principles

1. Recover and preserve authoritative project source before migration.
2. Keep a recoverable Git history; never replace the project with an unrelated rewrite.
3. Track each capability as planned, in progress, implemented, tested, or blocked.
4. Do not call a build, test, installer, or hardware check successful unless its result is recorded.
5. Keep credentials, tokens, and personal information out of Git.
6. Keep SHADOW voice-first; buttons support essential controls but must not substitute for spoken-command functionality.
7. Require explicit approval for consequential computer actions.

## Intended platform

Windows desktop, x64 initially, with compatibility work for ordinary Windows PCs. The user's stated low-resource test target is Windows 11, 4 GB RAM, Intel Core i3 3rd generation, and a low-end 1 GB AMD GPU. This is a target to validate, not a compatibility claim. The application should not require a dedicated GPU for its basic desktop and online-assistant paths.
