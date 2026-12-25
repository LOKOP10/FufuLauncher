# Security Policy

## Supported Versions

FufuLauncher-Lite does **not** include an automatic updater and maintains a single rolling release (`latest`) on GitHub for the installer and plugin assets. Before reporting a vulnerability, please check that the issue still reproduces on the current `master` branch or the latest assets in [Releases](https://github.com/LOKOP10/FufuLauncher-Lite/releases/tag/latest).

| Version | Supported |
| ------- | --------- |
| `latest` / `master` | :white_check_mark: |
| older builds | :x: |

## Reporting a Vulnerability

**Do NOT disclose security vulnerabilities or sensitive credentials in a public GitHub issue.**

Please report vulnerabilities privately via GitHub:

- Use **Security → Report a vulnerability** on [LOKOP10/FufuLauncher-Lite](https://github.com/LOKOP10/FufuLauncher-Lite/security) (Private Vulnerability Reporting).
- If private reporting is unavailable, open a minimal issue asking to establish a private channel without posting exploit details, logs, or tokens.

### What to Include

- The FufuLauncher-Lite commit hash or release asset version (and SHA-256)
- Your Windows version and build number (e.g., Windows 11 23H2, Build 22631)
- Detailed steps to reproduce the issue, or a proof of concept
- The potential impact (e.g., credential disclosure, outbound guard bypass, arbitrary code execution)

### What to Expect

- Reports are reviewed on a **best-effort** basis. Whether a report is accepted, declined, or deferred — and whether a fix is released — is decided case by case based on severity and scope.
- There is no guaranteed response time.
- Coordinated disclosure is appreciated: please refrain from making a report public until it has been reviewed.

## Scope

In scope:

- The FufuLauncher-Lite desktop application in this repository
- Outbound network restriction (`UpstreamNetworkGuard`) and local listeners
- Local storage and handling of account credentials and other sensitive data

Out of scope:

- Vulnerabilities in the game client itself — report them to the game vendor
- Vulnerabilities in third-party dependencies — report them upstream, though notifying this repository is welcome
- Issues in the upstream injection module — report them to [FufuLauncher.UnlockerIsland](https://github.com/CodeCubist/FufuLauncher.UnlockerIsland)

## Verifying Releases

Always download binaries and plugin packages directly from the [FufuLauncher-Lite Releases](https://github.com/LOKOP10/FufuLauncher-Lite/releases/tag/latest) page and verify the published **SHA-256** checksums listed in the release notes. Builds from this fork are community-compiled and are **not** code-signed via SignPath; verify integrity using the official SHA-256 hashes or build from source.
