# SHADOW

SHADOW is a new, greenfield Windows desktop AI companion project. Its product direction is informed by the user's requested Stonic AI experience: a character-led desktop companion with natural voice conversation, memory, configurable personality, skills, and everyday PC assistance.

## Clean-start rule

This repository is not a continuation of any previous SHADOW build. No old SHADOW source code, ZIP archives, executables, interface, design, feature implementation, or architecture may be recovered, imported, copied, adapted, or used as a reference. All application code and design will be created independently.

## Repository policy

- **Repository:** [Wahab-meer/Shadow](https://github.com/Wahab-meer/Shadow)
- **Visibility:** Public
- **License:** Proprietary. Public visibility does not grant a general software license.
- **Default branch:** `main`

## Product target

- Windows 10 and Windows 11, x64.
- Internet connection for cloud AI features.
- Microphone for voice interaction.
- No dedicated GPU requirement for core cloud-assisted use.
- Lightweight desktop client, with performance measured on ordinary PCs including 4GB RAM and 8GB+ systems.

Stonic AI's public requirements describe Windows 10/11 64-bit, internet, microphone, and 8GB+ RAM as a comfortable baseline. SHADOW will be tested on lower-memory systems rather than claiming compatibility without evidence.

## Current verified state

This repository now contains the first newly authored .NET 8 WPF desktop shell under `src/SHADOW.Desktop` and the `SHADOW.sln` solution. The shell provides a resizable Windows window and an original dark workspace layout. Microphone input, AI conversation, memory, PC actions, installer, and release packaging are not implemented yet. GitHub Actions is configured to build the solution on Windows; its first application build must pass before this foundation is considered verified.

## Project records

- [Feature register](docs/FEATURE-REGISTER.md)
- [Architecture](docs/ARCHITECTURE.md)
- [Roadmap](docs/ROADMAP.md)
- [Legacy exclusion policy](docs/SOURCE-RECOVERY.md)
- [Contributing](CONTRIBUTING.md)
- [Security](SECURITY.md)

## Delivery principles

1. Build a new product independently; do not use legacy SHADOW material.
2. Prioritize a reliable voice companion and the everyday skills described in the feature register.
3. Keep the app lightweight and cloud-assisted; do not require a gaming GPU.
4. Make privacy, memory controls, permissions, and cancellation visible.
5. Do not claim a feature, build, test, installer, or PC compatibility until it has been verified.
