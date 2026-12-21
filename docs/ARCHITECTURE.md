# Architecture

## Components
- Angular: local browser UI.
- ASP.NET Core: orchestration, validation, persistence, Ollama adapter.
- SQLite: local conversations and message history.
- Ollama: model lifecycle and inference in the first implementation.
- C++20: optional native boundary for OS / hardware inspection and future low-level integrations.

## Constraints
1. Do not duplicate Ollama model storage or inference in the API.
2. Keep inference behind an adapter so another runtime can be added later.
3. Keep local-only defaults explicit. LAN or remote access must be opt-in.
4. Never silently send prompts to a cloud endpoint.
5. Model downloads are user-initiated; model licenses differ.
6. Do not commit model weights or local database files.

## Streaming
The API exposes Server-Sent Events (SSE) from POST /api/chat. Angular uses Fetch and ReadableStream for token-by-token rendering. This must be tested against a running Ollama instance before being called production-ready.

## Native boundary
The C++ library currently reports OS family and logical CPU thread count. GPU / VRAM discovery is platform-specific and will be introduced behind dedicated adapters and tests.