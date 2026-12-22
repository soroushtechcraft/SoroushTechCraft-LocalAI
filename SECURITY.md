# Security Policy

## Supported versions
Reports are accepted for the latest code on `main`.

## Reporting
Do not disclose exploit details or secrets in public issues. Use GitHub private vulnerability reporting when available; otherwise contact the maintainer through the profile. Include affected commit, .NET/Node/Ollama versions, impact, and reproduction steps.

## Scope
The initial API is intended for loopback-only use. Do not expose the API or Ollama's unauthenticated endpoint to a LAN or public network without authentication, authorization, TLS, origin validation, and a threat-model review. Treat downloaded model weights and packages as third-party artifacts with separate licenses.

Never commit secrets. No independent security audit is claimed.