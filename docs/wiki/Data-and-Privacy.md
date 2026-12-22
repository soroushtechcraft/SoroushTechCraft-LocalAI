# Data and Privacy

## Local-first design

STC LocalAI Studio is designed to run against an Ollama instance on the same machine. In the default setup, chat prompts are sent to the local backend and then to the configured local Ollama endpoint. Conversation data is persisted in a local SQLite database.

The project does not intentionally fall back to a hosted model provider.

## What is stored

The current backend stores conversation and message data in SQLite. Ollama separately manages downloaded model artifacts. The model store and application database are distinct.

## Network activity

Internet access may be required for:

- installing operating-system prerequisites;
- restoring .NET and npm dependencies;
- downloading Ollama;
- pulling model weights;
- obtaining updates.

After setup and model download, local inference and local conversation workflows are designed to work without internet.

## Verify your own deployment

For sensitive environments:

1. inspect the configured Ollama base URL;
2. verify the API is bound to loopback;
3. monitor outbound network traffic during a test conversation;
4. inspect browser network requests;
5. protect the SQLite file and backups with OS permissions and disk encryption;
6. avoid adding third-party telemetry without an explicit privacy review.

## Limits of this statement

“Local-first” is an architectural goal, not a certification. Your operating system, browser, Ollama installation, model, dependencies, and any extensions may have their own telemetry or network behavior. Review those components separately.
