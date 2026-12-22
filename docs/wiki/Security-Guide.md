# Security Guide

## Default deployment posture

The development configuration is intended for local use. Keep the backend and Ollama bound to loopback:

- STC LocalAI API: `http://localhost:5080`
- Ollama: `http://127.0.0.1:11434`

Do not bind either service to `0.0.0.0` or expose it through a reverse proxy unless you have implemented an explicit security design.

## Core controls

- Restrict API access to trusted local origins.
- Keep the SQLite database and backups accessible only to the local user/service account.
- Do not commit credentials, API keys, tokens, or private configuration.
- Keep .NET, Node.js, npm packages, CMake, compiler toolchains, and GitHub Actions dependencies updated.
- Review model provenance, licenses, and model-card safety notes.
- Treat model output as untrusted content; do not execute generated commands automatically.
- Validate user input and enforce request-size/time limits before any network-facing deployment.

## Threats to consider

| Threat | Mitigation direction |
|---|---|
| Untrusted LAN access | Loopback binding; authenticated gateway if remote access is required |
| Prompt injection in retrieved content | Treat retrieved text as untrusted; isolate tools and permissions |
| Malicious model output | Never auto-execute commands or generated code |
| Database disclosure | File permissions, disk encryption, protected backups |
| Dependency compromise | Lockfiles, Dependabot, code scanning, review of updates |
| Resource exhaustion | Request limits, timeouts, concurrency controls, monitoring |

## Reporting vulnerabilities

Please follow the repository's [SECURITY.md](../../SECURITY.md) for private vulnerability reporting instructions. Do not publish exploit details in a public issue before maintainers have had a reasonable opportunity to investigate.

## Security status

The repository includes automated security-analysis configuration, but the presence of a workflow does not prove that every dependency or code path is secure. CI results, dependency alerts, secret-scanning status, and manual review must be evaluated continuously.

No independent third-party security audit or penetration test is claimed by this project.
